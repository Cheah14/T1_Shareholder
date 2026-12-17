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
        const fromDate = moment().startOf('month').format('YYYY-MM-DD');  
        const toDate = moment().endOf('month').format('YYYY-MM-DD');      
        this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
        this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);
        this.fromDate = fromDate;
        this.toDate = toDate;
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
        memberlist:{},
        memberlogin: [],
        memberwallet: [],
        memberId:"",
        gamevendor: '',
        gamename: '',
        sumTotalBetAmount: 0,
        sumPayoutAmount: 0,
        sumTotalNetAmount: 0,
        userId: CurrentUserId,
        // VueServerTable Property Start Here
        //vwName: 'vwBOffice_RptGameTransactionList',
        vwName: 'spBO_ReportGameTransaction',
        sortColumn: 'DateAction',
        filter: '',
        fromDate: '',
        toDate: '',
        columnName: 'WPTransId,MemberId,LoginUsername,DateAction,WalletType,CurrencyName,GameVendor,GameName,Descr,BetAmount,PayoutAmount,NetAmount,Status,StatusDescr',
        options: {
            headings: headings,
            sortable: ['DateAction'],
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
                this.$parent.isLoading = true;
                let fromDate = moment().startOf('month').format('YYYY-MM-DD');  
                let toDate = moment().format('YYYY-MM-DD');
                const params = {
                    table_name: this.$parent.vwName,
                    column_name: this.$parent.columnName,
                    //custom_filter: this.$parent.filter,
                    //custom_filter: (this.$parent.filter === ''
                    //    ? [
                    //        `[DateAction]>='${fromDate} 00:00:00.000' AND [DateAction]<='${toDate} 23:59:59.000'`
                    //    ].join(',') 
                    //    : this.$parent.filter),
                    custom_filter: (this.$parent.filter === ''
                                    ? [
                                        `'${this.$parent.username || ''}'`,
                                        `${this.$parent.currencyId || 0}`,
                                        `'${this.$parent.wallrtType || ''}'`,
                                        `'${this.$parent.status || ''}'`,
                                        `'${fromDate} 00:00:00.000'`,
                                        `'${toDate} 23:59:59.000'`,
                                        `'${this.$parent.gamevendor || ''}'`,
                                        `'${this.$parent.gamename || ''}'`,
                                        `${this.$parent.userId}`
                                      ].join(',')
                                    : this.$parent.filter),
                    sort_column: this.$parent.sortColumn,
                    page: this.page,
                    limit: this.limit,
                    orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
                    ascending: this.orderBy['ascending'] ? 1 : 0,
                    customQueries: this.customQueries,  
                    createbyId: this.$parent.userId           
                };
                return this.axios.get(`${baseUrl}/API/SearchList_SP`, {
                    params: params 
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
                    this.$parent.sumTotalBetAmount = this.$parent.sumPayoutAmount = this.$parent.sumTotalNetAmount = 0;
                    for (let i=0; i<data.length; i++)
                    {
                        this.$parent.sumTotalBetAmount += parseFloat(data[i].BetAmount.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumPayoutAmount += parseFloat(data[i].PayoutAmount.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalNetAmount += parseFloat(data[i].NetAmount.replace(/[^\d\.\-]/g, ""));
                    }
                }
                else {
                    this.$parent.sumTotalBetAmount = this.$parent.sumPayoutAmount = this.$parent.sumTotalNetAmount = 0;
                }
                return {
                    data: (isObjectEmpty(data) || resp.data.data.length === 4) ? [] : data,
                    count: resp.data.count
                }
            },
        },

    },

    methods: {
        comColumns(is_action = false, hiddenColumns = []) {
            let columnNameArr = this.columnName.split(',');
            // if (is_action) {
            //     columnNameArr.push('Actions');
            // }
            // if (hiddenColumn === 'GameId') {
            //     const memberIndex = columnNameArr.indexOf('GameId');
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
        },
        userDetail(memberid) {
            this.isLoading = true;

            Promise.all([
                axios.get(`${baseUrl}/API/GetMemberDetail2`, { params: { memberId: memberid } }),
                axios.get(`${baseUrl}/API/GetMemberSession`, { params: { memberId: memberid } })
            ])
            .then(([detailResponse, loginResponse]) => {
                this.memberlist = detailResponse.data;
                this.memberlogin = loginResponse.data;
                //console.log('Member Detail Response:', detailResponse);
                // ✅ Move showModal here — after data is ready
                this.$nextTick(() => {
                    const dialogEl = document.querySelector('#myModal');
                    if (dialogEl && typeof dialogEl.showModal === "function") {
                        dialogEl.showModal();
                    }
                });
            })
            .catch(error => {
                console.error(error);
            })
            .finally(() => {
                this.isLoading = false;
            });
        },
        onSearch() {
            this.isLoading = true;
            this.filter = "";
            this.username = this.$refs.username.value.trim();
            this.currencyId = this.$refs.currencyName.value;
            this.walletType = this.$refs.walletType.value;
            this.status = this.$refs.status.value;
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;
            this.gamename = this.$refs.gamename.value;
            this.gamevendor = this.$refs.gamevendor.value;

            // ✅ NO trailing comma
            this.filter = [
                `'${this.username}'`,
                `'${this.walletType}'`,
                `${this.currencyId}`,
                `'${this.status}'`,
                `'${fromDate} 00:00:00.000'`,
                `'${toDate} 23:59:59.000'`,
                `'${this.gamevendor}'`,
                `'${this.gamename}'`,
                `${this.userId}`
            ].join(',');
            
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.username = '';
            this.currencyName = '0';
            this.walletType = '';
            this.status = '';
            this.fromDate = '';
            this.toDate = '';
            this.gamevendor = '';
            this.gamename = '';

            this.$refs.username.value = '';
            this.$refs.currencyName.value = '0';
            this.$refs.walletType.value = '';
            this.$refs.status.value = '';
            this.$refs.datepickerfromdate.resetDate();
            this.$refs.datepickertodate.resetDate2();
            this.$refs.gamevendor.value = '';
            this.$refs.gamename.value = '';

            this.filter = '';
            const today = new Date();
            const fromDate = moment().startOf('month');
            this.$refs.datepickerfromdate.setDefaultDateValues(fromDate.toDate(), today);
            this.$refs.datepickertodate.setDefaultDateValues(fromDate.toDate(), today);
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
        getStatusColor(Status) {
            if (Status === 'W') {
                return 'green';
            } 
            else if(Status === 'L') {
                return 'red';
            }
            else {
                return 'orange';
            }
        },
        getStatusText(Status) {
            if (Status === 'W') {
                return 'Win';
            }
            else if(Status === 'L') {
                return 'Lose';
            }
            else {
                return 'Processing';
            }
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
        getEnable1(isEnableLogin) {
            if (isEnableLogin === true) {
                return 'green';
            } else {
                return 'red';
            }
        },   
        getEnable2(isEnableGame) {
            if (isEnableGame === true) {
                return 'green';
            } else {
                return 'red';
            }
        },    
        getEnable3(isEnableReferral) {
            if (isEnableReferral === true) {
              return 'green';
            } else {
              return 'red';
            }
        },       
        moneyFormat(price, sign = '') {
            if (price == null) return { value: sign + "0.00", class: '' };

            const numericValue = parseFloat(String(price).replace(/,/g, '')) || 0;
            const colorClass = numericValue < 0 ? 'text-red' : '';

            const roundedValue = Math.round(Math.abs(numericValue) * 100) / 100;

            const [integerPart, decimalPart = ''] = roundedValue.toString().split('.');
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
        removeBetAmount(BetAmount) {
            const numericValue = parseFloat(BetAmount);
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');
        
            return `${formattedInteger}.${paddedDecimalPart}`;
        },        
        removePayoutAmount(PayoutAmount) {
            const numericValue = parseFloat(PayoutAmount);
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');
        
            return `${formattedInteger}.${paddedDecimalPart}`;
        },   
        removeAdjustmentAmount(AdjustmentAmount) {
            const numericValue = parseFloat(AdjustmentAmount);
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');
        
            return `${formattedInteger}.${paddedDecimalPart}`;
        },  
        removeJackpotAmount(JackpotAmount) {
            const numericValue = parseFloat(JackpotAmount);
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');
        
            return `${formattedInteger}.${paddedDecimalPart}`;
        }, 
        // removeNetAmount(NetAmount) {
        //     const numericValue = parseFloat(NetAmount);
        //     const truncatedValue = Math.trunc(numericValue * 100) / 100;
        //     return truncatedValue.toFixed(2);
        // },  
        removeNetAmount(NetAmount) {
            const numericValue = parseFloat(NetAmount);
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');
        
            return `${formattedInteger}.${paddedDecimalPart}`;
        }, 
        dateChange(value) {
            const DATE_FORMAT = 'YYYY-MM-DD 00:00:00.000'; 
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
    }
});