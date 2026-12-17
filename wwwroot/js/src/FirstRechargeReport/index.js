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
        console.log('created');
        this.comColumns();
    },

    mounted() {
        console.log('mounted');
        const today = new Date();
        const fromDate = new Date(today);
        fromDate.setDate(fromDate.getDate() - 30);
        this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
        this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);

        this.fromDate = moment().subtract(60, 'days').format('YYYY-MM-DD');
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
        memberlogin: [],
        memberwallet: [],
        memberId:"",
        usernames:"",
        parentId:memberparentid,
        // VueServerTable Property Start Here
        vwName: 'spBoffice_FirstRechargeReport',
        fromDate: '',
        toDate: '',
        sortColumn: 'MemberId',
        filter: '',
        columnName: 'MemberId,Username,TotalAccumulateDeposit,TotalAccumulateWithdraw,TotalCountWithdraw,FirstDepositAmount,DepositType,FirstDepositDate',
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
                this.$parent.isLoading = true;
                let fromDate = moment().subtract(30, 'days').format('YYYY-MM-DD');
                let toDate = moment().format('YYYY-MM-DD');
                const params = {
                    table_name: this.$parent.vwName,
                    column_name: this.$parent.columnName,
                    //custom_filter: this.$parent.filter,
                    custom_filter: (this.$parent.filter === ''
                        ? [
                            this.$parent.usernames ? `'${this.$parent.usernames}'` : `''`,  
                            `'${fromDate} 00:00:00.000'`,                                  
                            `'${toDate} 23:59:59.000'`,                         
                            this.$parent.parentId
                        ].join(',') 
                        : this.$parent.filter),
                    sort_column: this.$parent.sortColumn,
                    page: this.page,
                    limit: this.limit,
                    orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
                    ascending: this.orderBy['ascending'] ? 1 : 0,
                    customQueries: this.customQueries,
                    parentId: this.$parent.parentId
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
            // if (is_action) {
            //     columnNameArr.push('Actions');
            // }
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
            this.username = this.$refs.username.value;
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;

            if (fromDate != null && toDate != null) {
                this.filter = `${this.username ? `'${this.username}'` : `''`}, ` +
                              `'${fromDate} 00:00:00.000', '${toDate} 23:59:59.000', ` +
                              `${this.parentId}`;
            }
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.username = '';
            this.fromDate = '';
            this.toDate = '';

            this.$refs.username.value = '';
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
        // removeTotalAccumulateDeposit(TotalAccumulateDeposit) {
        //     return TotalAccumulateDeposit.replace(/\.?0+$/, '');
        // },
        removeTotalAccumulateDeposit(TotalAccumulateDeposit) {
            const numericValue = parseFloat(TotalAccumulateDeposit);
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');

            return `${formattedInteger}.${paddedDecimalPart}`;
        },
        // removeTotalAccumulateWithdraw(TotalAccumulateWithdraw) {
        //     return TotalAccumulateWithdraw.replace(/\.?0+$/, '');
        // },
        removeTotalAccumulateWithdraw(TotalAccumulateWithdraw) {
            const numericValue = parseFloat(TotalAccumulateWithdraw);
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');

            return `${formattedInteger}.${paddedDecimalPart}`;
        },
        // removeFirstDepositAmount(FirstDepositAmount) {
        //     return FirstDepositAmount.replace(/\.?0+$/, '');
        // }, 
        removeFirstDepositAmount(FirstDepositAmount) {
            const numericValue = parseFloat(FirstDepositAmount);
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