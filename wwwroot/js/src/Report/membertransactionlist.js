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
        userId: CurrentUserId,
        // VueServerTable Property Start Here
        //vwName: 'vwBOffice_RptMemberTransactionHistory',
        vwName: 'spBO_ReportWalletTransaction',
        sortColumn: 'Date',
        filter: '',
        fromDate: '',
        toDate: '',
        columnName: 'TransId,MemberId,Username,Date,WalletType,CurrencyName,TransTypeDescr,BalBefore,Amount,BalAfter,Status,Remark,ExtLink',
        options: {
            headings: headings,
            sortable: ['TransId'],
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
                //let fromDate = moment().subtract(30, 'days').format('YYYY-MM-DD');
                let fromDate = moment().startOf('month').format('YYYY-MM-DD');  
                let toDate = moment().format('YYYY-MM-DD');
                const params = {
                    table_name: this.$parent.vwName,
                    column_name: this.$parent.columnName,
                    //custom_filter: this.$parent.filter,
                    //custom_filter: (this.$parent.filter === '' ? [`[Date]>='${fromDate} 00:00:00.000' AND [Date]<='${toDate} 23:59:59.000'`].join(',') : this.$parent.filter),
                    custom_filter: (this.$parent.filter === ''
                                    ? [
                                        `'${this.$parent.username || ''}'`,
                                        `'${this.$parent.transType || ''}'`,
                                        `${this.$parent.currencyId || 0}`,
                                        `'${this.$parent.status || ''}'`,
                                        `'${fromDate} 00:00:00.000'`,
                                        `'${toDate} 23:59:59.000'`,
                                        `${this.$parent.userId}`
                                      ].join(',')
                                    : this.$parent.filter),
                    sort_column: this.$parent.sortColumn,
                    page: this.page,
                    limit: this.limit,
                    orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
                    ascending: this.orderBy['descending'] ? 1 : 0,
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
            this.transType = this.$refs.transType.value;
            this.status = this.$refs.status.value;
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;

            // ✅ NO trailing comma
            this.filter = [
                `'${this.username}'`,
                `'${this.transType}'`,
                `${this.currencyId}`,
                `'${this.status}'`,
                `'${fromDate} 00:00:00.000'`,
                `'${toDate} 23:59:59.000'`,
                `${this.userId}`
            ].join(',');

            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.username = '';
            this.currencyName = '0';
            this.transType = '';
            this.status = '';
            this.fromDate = '';
            this.toDate = '';

            this.$refs.username.value = '';
            this.$refs.currencyName.value = '0';
            this.$refs.transType.value = '';
            this.$refs.status.value = '';
            this.$refs.datepickerfromdate.resetDate();
            this.$refs.datepickertodate.resetDate2();

            this.filter = '';
            const today = new Date();
            const fromDate = moment().startOf('month');
            this.$refs.datepickerfromdate.setDefaultDateValues(fromDate.toDate(), today);
            this.$refs.datepickertodate.setDefaultDateValues(fromDate.toDate(), today);
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
        getStatusColor(Status) {
            if (Status === 'A') {
                return 'green';
            } 
            else if(Status === 'X') {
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
        // removeBalBefore(BalBefore) {
        //     return BalBefore.replace(/\.?0+$/, '');
        // }, 
        // removeAmount(Amount) {
        //     return Amount.replace(/\.?0+$/, '');
        // }, 
        // removeBalAfter(BalAfter) {
        //     return BalAfter.replace(/\.?0+$/, '');
        // },
        // removeBalBefore(BalBefore) {
        //     const numericValue = parseFloat(BalBefore);
        //     const truncatedValue = Math.trunc(numericValue * 100) / 100;
        //     return truncatedValue.toFixed(2);
        // },
        removeBalBefore(BalBefore) {
            const numericValue = parseFloat(BalBefore);
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');

            return `${formattedInteger}.${paddedDecimalPart}`;
        },  
        // removeAmount(Amount) {
        //     const numericValue = parseFloat(Amount);
        //     const truncatedValue = Math.trunc(numericValue * 100) / 100;
        //     return truncatedValue.toFixed(2);
        // },  
        removeAmount(Amount) {
            const numericValue = parseFloat(Amount);
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');

            return `${formattedInteger}.${paddedDecimalPart}`;
        },
        // removeBalAfter(BalAfter) {
        //     const numericValue = parseFloat(BalAfter);
        //     const truncatedValue = Math.trunc(numericValue * 100) / 100;
        //     return truncatedValue.toFixed(2);
        // },  
        removeBalAfter(BalAfter) {
            const numericValue = parseFloat(BalAfter);
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');

            return `${formattedInteger}.${paddedDecimalPart}`;
        },
        dateChange(value) {
            const DATE_FORMAT = 'YYYY-MM-DD 00:00:00.000'; // Replace with your date format
            const DATE_FORMAT2 = 'YYYY-MM-DD 23:59:59.000';
      
            let fromDate = '';
            let toDate = '';
      
            if (value === '0') { // Today
              fromDate = moment().format(DATE_FORMAT);
              toDate = moment().format(DATE_FORMAT2);
            } else if (value === '-1') { // Yesterday
              fromDate = moment().subtract(1, 'days').format(DATE_FORMAT);
              toDate = moment().subtract(1, 'days').format(DATE_FORMAT2);
            } else if (value === '7') { // This Week
              fromDate = moment().startOf('week').format(DATE_FORMAT);
              toDate = moment().endOf('week').format(DATE_FORMAT2);
            } else if (value === '-7') { // Last Week
              fromDate = moment().subtract(1, 'weeks').startOf('week').format(DATE_FORMAT);
              toDate = moment().subtract(1, 'weeks').endOf('week').format(DATE_FORMAT2);
            } else if (value === '30') { // This Month
              fromDate = moment().startOf('month').format(DATE_FORMAT);
              toDate = moment().endOf('month').format(DATE_FORMAT2);
            } else if (value === '-30') { // Last Month
              fromDate = moment().subtract(1, 'months').startOf('month').format(DATE_FORMAT);
              toDate = moment().subtract(1, 'months').endOf('month').format(DATE_FORMAT2);
            } else {
              Toastr('error', 'Invalid date selection.');
              return false;
            }
            // console.log(fromDate);
            // console.log(toDate);
            // Now, directly update the date pickers using $refs
            this.$refs.datepickerfromdate.setSelectFromDateValues(fromDate);
            this.$refs.datepickertodate.setSelectToDateValues(toDate);
        },
    }
});