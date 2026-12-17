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
        this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
        this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);

        this.fromDate = moment().subtract(30, 'days').format('YYYY-MM-DD');
        this.toDate = moment().format('YYYY-MM-DD');
         this.fetchGrandTotal();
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
        //vwName: 'spBOffice_RptDownlineUsageBehavior',
        vwName: 'spBO_ReportDownlineUsageBehavior',
        sortColumn: '',
        fromDate: '',
        toDate: '',
        gameVendors:'',
        gameCategories:'',
        groupType:'V',
        usernames:'',
        timePeriod:'',
        filter: '',
        sumTotalTicket: 0,
        sumTotalTurnover: 0,
        sumTotalRealBet: 0,
        sumTotalWinLoss: 0,
        sumTotalCompany: 0,
        sumTotalJackpotContribute: 0,
        sumTotalJackpotWin: 0,
        sumTotalMarketMargin: 0,
        sumTotalProfitMargin: 0,
        grandTotal: {
            TransCount: 0,
            Turnover: 0,
            Valid: 0,
            Profit: 0,
            Contribute: 0,
            Jackpot: 0,
            MarketMargin: 0,
            ProfitMargin: 0
        },
        columnName: 'Member,Vendor,Category,TransCount,Turnover,Valid,Profit,Contribute,Jackpot,MarketMargin,ProfitMargin',
        options: {
            headings: headings,
            sortable: ['Turnover','Valid','Profit','MarketMargin','ProfitMargin'],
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
                console.log(this.$parent.userId);
                this.$parent.isLoading = true;
                let fromDate = moment().subtract(30, 'days').format('YYYY-MM-DD');
                let toDate = moment().format('YYYY-MM-DD');
                const params = {
                table_name: this.$parent.vwName,
                column_name: this.$parent.columnName,
                custom_filter:
                    (this.$parent.filter === ''
                        ? [
                            `'${this.$parent.groupType || ''}'`,
                            `'${fromDate} 00:00:00.000'`,
                            `'${toDate} 23:59:59.000'`,
                            `'${this.$parent.timePeriod || ''}'`,
                            `'${this.$parent.gameVendors || ''}'`,
                            `'${this.$parent.gameCategories || ''}'`,
                            `'${this.$parent.usernames || ''}'`,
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
                if (!isObjectEmpty(data) && resp.data.data.length > 4)
                {
                    this.$parent.sumTotalTicket = this.$parent.sumTotalTurnover = this.$parent.sumTotalRealBet = this.$parent.sumTotalWinLoss = this.$parent.sumTotalCompany = this.$parent.sumTotalJackpotContribute = this.$parent.sumTotalJackpotWin =  0;
                    this.$parent.sumTotalMarketMargin = this.$parent.sumTotalProfitMargin = 0;
                    for (let i=0; i<data.length; i++)
                    {
                        this.$parent.sumTotalTicket += parseFloat(data[i].TransCount.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalTurnover += parseFloat(data[i].Turnover.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalRealBet += parseFloat(data[i].Valid.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalWinLoss += parseFloat(data[i].Profit.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalCompany += parseFloat(data[i].Profit.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalJackpotContribute += parseFloat(data[i].Contribute.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalJackpotWin += parseFloat(data[i].Jackpot.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalMarketMargin += parseFloat(data[i].MarketMargin.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalProfitMargin += parseFloat(data[i].ProfitMargin.replace(/[^\d\.\-]/g, ""));
                    }
                }
                else {
                    this.$parent.sumTotalTicket = this.$parent.sumTotalTurnover = this.$parent.sumTotalRealBet = this.$parent.sumTotalWinLoss = this.$parent.sumTotalCompany = this.$parent.sumTotalJackpotContribute = this.$parent.sumTotalJackpotWin =  0;
                    this.$parent.sumTotalMarketMargin = this.$parent.sumTotalProfitMargin = 0;
                }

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
            this.filter = "";
            //let selectedUsernames = Array.from(this.$refs.usernames.selectedOptions).map(option => option.value);
            let selectedgameVendors = Array.from(this.$refs.gameVendors.selectedOptions).map(option => option.value);
            let selectedgameCategories = Array.from(this.$refs.gameCategories.selectedOptions).map(option => option.value);
            this.usernames = this.$refs.Username.value; // selectedUsernames.join('|');
            this.gameVendors = selectedgameVendors.join('|');
            this.gameCategories = selectedgameCategories.join('|');
            this.timePeriod = this.$refs.timePeriod.value;
            this.groupType = this.$refs.groupType.value;
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;
            
console.log(this.usernames);
            if (fromDate != null && toDate != null) {
                this.filter = `${this.groupType ? `'${this.groupType}'` : `''`}, ` +
                              `'${fromDate} 00:00:00.000', '${toDate} 23:59:59.000', ` +
                              `${this.timePeriod ? `'${this.timePeriod}'` : `''`}, ` +
                              `${this.gameVendors ? `'${this.gameVendors}'` : `''`}, ` +
                              `${this.gameCategories ? `'${this.gameCategories}'` : `''`}, ` +
                              `${this.usernames ? `'${this.usernames}'` : `''`}, ` + 
                              `${this.userId}`;
            }
            this.isLoading = false;
            this.$refs.datatable.refresh();
            this.fetchGrandTotal();
        },

        resetFilters() {
            this.isLoading = true;
            this.timePeriod = '';
            this.usernames = '';
            this.gameVendors = '';
            this.gameCategories = '';
            this.fromDate = '';
            this.toDate = '';
            this.groupType = '';

            //$(this.$refs.usernames).val(null).trigger('change');
            $(this.$refs.gameVendors).val(null).trigger('change');
            $(this.$refs.gameCategories).val(null).trigger('change');
            this.$refs.timePeriod.value = '';
            this.$refs.groupType.value = '';

            this.$refs.datepickerfromdate.resetDate();
            this.$refs.datepickertodate.resetDate2();

            this.filter = '';
            const today = new Date();
            const fromDate = new Date(today);
            fromDate.setDate(fromDate.getDate() - 30);
            this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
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

        fetchGrandTotal() {
            this.isLoading = true;

            let fromDate = this.fromDate || moment().subtract(30, 'days').format('YYYY-MM-DD');
            let toDate = this.toDate || moment().format('YYYY-MM-DD');

            const params = {
                table_name: 'spBO_ReportDownlineUsageBehaviorGrandTotal',
                column_name: this.columnName,
                custom_filter: (this.filter === '' || !this.filter
                                ? (this.groupType ? `'${this.groupType}'` : `''`) + `,` +
                                `'${fromDate} 00:00:00.000','${toDate} 23:59:59.000',` +
                                (this.timePeriod ? `'${this.timePeriod}'` : `''`) + `,` +
                                (this.gameVendors ? `'${this.gameVendors}'` : `''`) + `,` +
                                (this.gameCategories ? `'${this.gameCategories}'` : `''`) + `,` +
                                (this.usernames ? `'${this.usernames}'` : `''`) + `, ` +
                                this.userId
                                : this.filter),
                sort_column: this.sortColumn,
                page: 1,
                limit: 1000,
                orderBy: this.sortColumn,
                ascending: 1,
                customQueries: [],
            };

            this.axios.get(`${this.BASE_URL}/API/SearchList_SP`, { params })
                .then(response => {
                    this.isLoading = false;
                    const data = JSON.parse(response.data.data);
                    const gt = data[0] || {};

                    this.grandTotal = {
                        TransCount: Number(gt.TransCount || 0),
                        Turnover: Number(gt.Turnover || 0),
                        Valid: Number(gt.Valid || 0),
                        Profit: Number(gt.Profit || 0),
                        Contribute: Number(gt.Contribute || 0),
                        Jackpot: Number(gt.Jackpot || 0),
                        MarketMargin: Number(gt.MarketMargin || 0),
                        //ProfitMargin: Number(gt.ProfitMargin || 0)
                        ProfitMargin: parseFloat(String(gt.ProfitMargin).replace(/,/g, '') || 0)
                    };

                })
                .catch(err => {
                    this.isLoading = false;
                    console.error('Error fetching grand total:', err);
                });
            }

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