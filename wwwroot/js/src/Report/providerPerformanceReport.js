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
        //const fromDate = new Date(today);
        //fromDate.setDate(fromDate.getDate() - 30);
        // this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
        // this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);

        // this.fromDate = moment().subtract(60, 'days').format('YYYY-MM-DD');
        // this.toDate = moment().format('YYYY-MM-DD');
        this.$refs.datepickerfromdate.setDefaultDateValues(today, today);
        this.$refs.datepickertodate.setDefaultDateValues(today, today);

        // Store today in data
        this.fromDate = moment().format('YYYY-MM-DD');
        this.toDate = moment().format('YYYY-MM-DD');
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
        userId: CurrentUserId,
        // VueServerTable Property Start Here
        vwName: 'spBO_ProviderPerformanceReport',
        sortColumn: '',
        fromDate: '',
        toDate: '',
        gameVendors:'',
        gameCategories:'',
        gameName:'',
        usernames:'',
        filter: '',
        columnName: 'Vendor,Category,Game,TotalBet,TotalPayout,TotalGGR,WinPercentage',
        options: {
            headings: headings,
            sortable: ['TotalBet','TotalPayout','TotalGGR','WinPercentage'],
            sortIcon: {
                        base: 'fa',           // base icon class
                        up: 'fa-arrow-up',    // ascending icon
                        down: 'fa-arrow-down',// descending icon
                        is: 'fa-arrow-up'     // default icon if you want
                      },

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
                //console.log(this.$parent.userId);
                this.$parent.isLoading = true;
                let fromDate = moment().format('YYYY-MM-DD');
                let toDate = moment().format('YYYY-MM-DD');
                const params = {
                table_name: this.$parent.vwName,
                column_name: this.$parent.columnName,
                custom_filter:
                    (this.$parent.filter === ''
                        ? [
                            `'${fromDate} 00:00:00.000'`,
                            `'${toDate} 23:59:59.000'`,
                            `'${this.$parent.gameVendors || ''}'`,
                            `'${this.$parent.gameCategories || ''}'`,
                            `'${this.$parent.gameName || ''}'`,
                            `'${this.$parent.userId}'`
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
            responseAdapter: function(resp) {
                this.$parent.isLoading = false;
                const data = JSON.parse(resp.data.data);
            
                return {
                    data: (isObjectEmpty(data) || resp.data.data.length === 4) ? [] : data,
                    count: resp.data.count
                }
            }
        },
    },

    methods: {
        comColumns(is_action = false, hiddenColumns = []) {
            let columnNameArr = this.columnName.split(',');
            if (is_action) {
                const profitIndex = columnNameArr.indexOf('Profit');
                if (profitIndex !== -1) {
                    columnNameArr.splice(profitIndex + 1, 0, 'Company');
                }
            }
            // if (hiddenColumn === 'MemberId') {
            //     const memberIndex = columnNameArr.indexOf('MemberId');
            //     if (memberIndex !== -1) {
            //     columnNameArr.splice(memberIndex, 1);
            //     }
            // }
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

        onSearch() {
            this.isLoading = true;
            this.filter = "";
            let selectedgameVendors = Array.from(this.$refs.gameVendors.selectedOptions).map(option => option.value);
            let selectedgameCategories = Array.from(this.$refs.gameCategories.selectedOptions).map(option => option.value);
            this.gameVendors = selectedgameVendors.join('|');
            this.gameCategories = selectedgameCategories.join('|');
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;
            this.gamename = this.$refs.gamename.value;

            if (fromDate != null && toDate != null) {
                this.filter = `'${fromDate} 00:00:00.000', '${toDate} 23:59:59.000', ` +
                              `${this.gameVendors ? `'${this.gameVendors}'` : `''`}, ` +
                              `${this.gameCategories ? `'${this.gameCategories}'` : `''`}, ` +
                              `${this.gamename ? `'${this.gamename}'` : `''`}, ` +
                              `${this.userId}`;
            }
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.gameVendors = '';
            this.gameCategories = '';
            this.fromDate = '';
            this.toDate = '';
            this.gamename = '';

            $(this.$refs.gameVendors).val(null).trigger('change');
            $(this.$refs.gameCategories).val(null).trigger('change');
            this.$refs.gamename.value = '';

            this.$refs.datepickerfromdate.resetDate();
            this.$refs.datepickertodate.resetDate2();

            this.filter = '';
            const today = new Date();
            this.$refs.datepickerfromdate.setDefaultDateValues(today, today);
            this.$refs.datepickertodate.setDefaultDateValues(today, today);
            // const today = new Date();
            // const fromDate = new Date(today);
            // fromDate.setDate(fromDate.getDate() - 30);
            // this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
            // this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);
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
        
        // moneyFormat(price, sign = '') {
        //     if (price == null) return { value: sign + "0.00", class: '' }; 
        //     const numericValue = parseFloat(String(price).replace(/,/g, ''));
        //     const colorClass = numericValue < 0 ? 'text-red' : ''; 
        //     const absoluteValue = Math.abs(numericValue).toFixed(2);
        //     const [integerPart, decimalPart] = absoluteValue.split('.'); 
        //     const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ','); 
        
        //     let returnValue = `${formattedInteger}.${decimalPart}`;
        
        //     if (numericValue < 0) {
        //         returnValue = '-' + returnValue;
        //     }
        
        //     return {
        //         value: sign + returnValue,
        //         class: colorClass
        //     };
        // },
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
        
        dateChange(value) {
            const DATE_FORMAT = 'YYYY-MM-DD 00:00:00.000'; // Replace with your date format
            const DATE_FORMAT2 = 'YYYY-MM-DD 23:59:59.000';
      
            let fromDate = '';
            let toDate = '';
      
            if (value === '0') { 
              fromDate = moment().format(DATE_FORMAT);
              toDate = moment().format(DATE_FORMAT2);
            } else if (value === '-1') { 
              fromDate = moment().subtract(1, 'days').format(DATE_FORMAT);
              toDate = moment().subtract(1, 'days').format(DATE_FORMAT2);
            } else if (value === '7') { 
              fromDate = moment().startOf('week').format(DATE_FORMAT);
              toDate = moment().endOf('week').format(DATE_FORMAT2);
            } else if (value === '-7') {
              fromDate = moment().subtract(1, 'weeks').startOf('week').format(DATE_FORMAT);
              toDate = moment().subtract(1, 'weeks').endOf('week').format(DATE_FORMAT2);
            } else if (value === '30') { 
              fromDate = moment().startOf('month').format(DATE_FORMAT);
              toDate = moment().endOf('month').format(DATE_FORMAT2);
            } else if (value === '-30') {
              fromDate = moment().subtract(1, 'months').startOf('month').format(DATE_FORMAT);
              toDate = moment().subtract(1, 'months').endOf('month').format(DATE_FORMAT2);
            } else {
              Toastr('error', 'Invalid date selection.');
              return false;
            }
            // console.log(fromDate);
            // console.log(toDate);
            this.$refs.datepickerfromdate.setSelectFromDateValues(fromDate);
            this.$refs.datepickertodate.setSelectToDateValues(toDate);
        },

        // changeCompany(price, sign = '') {
        //     const adjustedPrice = price * -1;
        //     const colorClass = adjustedPrice < 0 ? 'text-red' : '';
        //     const pieces = parseFloat(adjustedPrice).toFixed(2).split('');
        //     let ii = pieces.length - 3;
        //     while ((ii -= 3) > 0) {
        //         pieces.splice(ii, 0, ',');
        //     }
            
        //     let returnValue = pieces.join('');
        //     if (returnValue.indexOf('-') === 0 && returnValue.indexOf(',') === 1) {
        //         returnValue = '-' + returnValue.substring(2, returnValue.length);
        //     }
        //     return {
        //         value: sign + returnValue,
        //         class: colorClass
        //     };
        // },  
    }
});