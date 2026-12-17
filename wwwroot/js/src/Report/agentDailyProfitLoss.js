import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import DatePickerFromDate from '../../VueComponents/DatePickerFromDate.vue';
import DatePickerToDate from '../../VueComponents/DatePickerToDate.vue';
import Currencytable from '../../VueComponents/Currencytable';
import Dialog2 from '../../VueComponents/Dialog2';
import moment from 'moment';

Vue.use(ServerTable, {}, false, 'bootstrap4');
Vue.use(VueAxios, axios);

const headings = JSON.parse(document.getElementById('headings').value);

const app = new Vue({
    el: '#app',

    created() {
        this.comColumns();
    },

    mounted() {
        const today = new Date();
        const fromDate = new Date(today);
        fromDate.setDate(fromDate.getDate() - 30);
        this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);
        this.toDate = moment().format('YYYY-MM-DD');
        console.log("baseUrl" + baseUrl);
    },

    components: {
        'clip-loader': ClipLoader,
        'date-picker-from-date': DatePickerFromDate,
        'date-picker-to-date': DatePickerToDate,
        'currencytable': Currencytable,
        'dialog2': Dialog2,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        memberlist: {},
        memberId:"",
        //userId: CurrentUserId,
        vwName: 'spBO_AgentProfitLossByCategory',
        sortColumn: 'Priority',
        fromDate: '',
        toDate: '',
        baseCurrency: BaseCurrency,
        BaseCurrencyName: window.BaseCurrencyName || '',
        gameVendors:'',
        gameCategories:'',
        groupType:'V',
        usernames:'',
        timePeriod:'',
        filter: '',
        sumTotalStake: 0,
        sumTotalPayout: 0,
        sumGross: 0,
        sumTotalExpenses: 0,
        sumNet: 0,
        
        columnName: 'GCategoryId,Name,TotalStake,TotalValid,TotalPayout,Gross,TotalExpenses,Net',
        options: {
            headings: headings,
            sortable: [],
            filterable: [],
            //EDITABLE TEXT OPTIONS:
            texts: {
                count: localizedText1,
                noResults: localizedText2,
            },
            customFilters: [],
            perPageValues: [], 
            requestFunction: function (data) {
                // console.log(this.$parent.comColumns(true));
                //console.log(this.$parent.baseCurrency);
                this.$parent.isLoading = true;
                let fromDate = moment().subtract(30, 'days').format('YYYY-MM-DD');
                let toDate = moment().format('YYYY-MM-DD');
                const params = {
                table_name: this.$parent.vwName,
                column_name: this.$parent.columnName,
                //custom_filter: this.$parent.filter,
                custom_filter:
                    (this.$parent.filter === ''
                        ? [
                            `'${toDate}'`,
                            `'${toDate}'`,
                            `'${this.$parent.baseCurrency}'`
                        ].join(',')
                        : this.$parent.filter),
                sort_column: this.$parent.sortColumn,
                page: this.page,
                limit: this.limit,
                orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
                ascending: this.orderBy['ascending'] ? 1 : 0,
                customQueries: this.customQueries,
            };
                return this.axios.get(`${baseUrl}/API/SearchList_SP`, {
                    params: params,
                }).catch(function (e) {
                    this.$parent.isLoading = false;
                    this.dispatch('error', e);
                }.bind(this));
            },
            responseAdapter: function (resp) {
                this.$parent.isLoading = false;
                const data = JSON.parse(resp.data.data);

                // Reset sums
                this.$parent.sumTotalStake = 0;
                this.$parent.sumTotalPayout = 0;
                this.$parent.sumGross = 0;
                this.$parent.sumTotalExpenses = 0;
                this.$parent.sumNet = 0;

                if (Array.isArray(data)) {
                    data.forEach(row => {
        
                        const totalStake = Number(String(row.TotalStake || 0).replace(/,/g, ''));
                        const totalPayout = Number(String(row.TotalPayout || 0).replace(/,/g, ''));
                        const gross = Number(String(row.Gross || 0).replace(/,/g, ''));
                        const totalExpenses = Number(String(row.TotalExpenses || 0).replace(/,/g, ''));
                        const net = Number(String(row.Net || 0).replace(/,/g, ''));

                        this.$parent.sumTotalStake += totalStake;
                        this.$parent.sumTotalPayout += totalPayout;
                        this.$parent.sumGross += gross;
                        this.$parent.sumTotalExpenses += totalExpenses;
                        this.$parent.sumNet += net;
                    });
                }

                return {
                    data: (isObjectEmpty(data) || resp.data.data.length === 4) ? [] : data,
                    count: resp.data.count
                };
            }
            // responseAdapter: function(resp) {
            //     this.$parent.isLoading = false;
            //     const data = JSON.parse(resp.data.data);
            //     return {
            //         data: (isObjectEmpty(data) || resp.data.data.length === 4) ? [] : data,
            //         count: resp.data.count
            //     }
            // }
        },
    },

    methods: {
        comColumns(is_action = false, hiddenColumns = []) {
            let columnNameArr = this.columnName.split(',');
            if (is_action) {
                columnNameArr.push('Actions');
                columnNameArr.push('Action2');
            }
            hiddenColumns.forEach(column => {
                const columnIndex = columnNameArr.indexOf(column);
                if (columnIndex !== -1) {
                    columnNameArr.splice(columnIndex, 1);
                }
            });
            return columnNameArr;
        },
        handleSelectChange(selectedValue) {
            if (this.$refs.datatable) {
                this.$refs.datatable.setLimit(parseInt(selectedValue));
            }
            //console.log('Selected value:', selectedValue);
        },
        userDetail(memberid) {
            this.isLoading = true;
            //console.log(memberid);
            document.querySelector('#myModal').showModal();
            axios.get(`${baseUrl}/API/GetMemberDetail`,{
                params: {
                    memberId: memberid,
                },
            })
            .then(response => {
                this.isLoading = false;
                this.memberlist = response.data;
                //console.log(response.data);
            })
            .catch(error => {
                this.isLoading = false;
                console.log(error)
            })
        },
        onSearch() {
            this.isLoading = true;

            // Ensure refs exist
            const datePickerTo = this.$refs.datepickertodate;

            // if (!baseCurrencyInput || !datePickerTo) {
            //     console.error('Required refs are missing');
            //     this.isLoading = false;
            //     return;
            // }

            const toDate = datePickerTo.toDate;

            // Build the filter string
            this.filter = `'${toDate}','${toDate}','${this.baseCurrency}'`;

            this.isLoading = false;
            this.$refs.datatable.refresh();

        },


        resetFilters() {
            this.isLoading = true;
            //this.fromDate = '';
            this.toDate = '';

            //this.$refs.datepickerfromdate.resetDate();
            this.$refs.datepickertodate.resetDate2();

            this.filter = '';
            const today = new Date();
            const fromDate = new Date(today);
            fromDate.setDate(fromDate.getDate() - 30);
            //this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
            this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);
            this.isLoading = false;
            this.$refs.datatable.refresh();
            
        },
        getStatusColor1(status) {
            if (status === 'A') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getStatusColor2(status) {
            if (status === 'A') {
                return 'green';
            } else {
                return 'red';
            }
        },   

        formatMoney(value) {
            if (value === null || value === undefined) return '0.00';

            // Remove commas and convert to number
            const numericValue = parseFloat(String(value).replace(/,/g, ''));

            // Handle invalid numbers
            if (isNaN(numericValue)) return '0.00';

            return numericValue.toLocaleString(undefined, { 
                minimumFractionDigits: 2, 
                maximumFractionDigits: 2 
            });
        },


        moneyFormat(price, sign = '') {
            if (price == null) return { value: sign + "0.00", class: '' };
        
            const numericValue = parseFloat(String(price).replace(/,/g, ''));
            const colorClass = numericValue < 0 ? 'text-red' : '';
            const truncatedValue = Math.trunc(Math.abs(numericValue) * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
        
            let returnValue = `${formattedInteger}.${paddedDecimalPart}`;
            if (numericValue < 0) {
                returnValue = '-' + returnValue;
            }
        
            return {
                value: sign + returnValue,
                class: colorClass
            };
        },
        changeCompany(price, sign = '') {
            const adjustedPrice = price * -1;
            const colorClass = adjustedPrice < 0 ? 'text-red' : '';
            const truncatedValue = Math.trunc(Math.abs(adjustedPrice) * 100) / 100;
            const pieces = truncatedValue.toString().split('');
            if (!pieces.includes('.')) {
                pieces.push('.', '0', '0');
            } else {
                const decimalIndex = pieces.indexOf('.');
                const decimalLength = pieces.length - decimalIndex - 1;
                if (decimalLength < 2) {
                    for (let i = 0; i < 2 - decimalLength; i++) {
                        pieces.push('0');
                    }
                }
            }
            let ii = pieces.indexOf('.') - 3;
            while (ii > 0) {
                pieces.splice(ii, 0, ',');
                ii -= 3;
            }
            let returnValue = pieces.join('');
            if (adjustedPrice < 0) {
                returnValue = '-' + returnValue;
            }
        
            return {
                value: sign + returnValue,
                class: colorClass
            };
        },
        
    },
    
});