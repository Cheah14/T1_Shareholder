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
        fromDate.setDate(fromDate.getDate() - 180);
        this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
        this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);

        this.fromDate = moment().subtract(60, 'days').format('YYYY-MM-DD');
        this.toDate = moment().format('YYYY-MM-DD');
        this.filter = `${this.userId},'${this.fromDate} 00:00:00.000', '${this.toDate} 23:59:59.000', ${this.userId}`;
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
        userId: CurrentUserId,
        memberlist: {},
        memberlogin: [],
        memberwallet: [],
        memberId:"",
        // VueServerTable Property Start Here
        vwName: 'spBOffice_RptWinLoss_Agent',
        sortColumn: 'MemberId',
        fromDate: '',
        toDate: '',
        filter: '',
        sumTotalBet: 0,
        sumTotalComm: 0,
        sumTotalPayout: 0,
        sumTotalAdjustment: 0,
        sumTotalJackpot: 0,
        sumDownlineBet: 0,
        sumDownlineComm: 0,
        sumDownlinePayout: 0,
        sumDownlineAdjustment: 0,
        sumDownlineJackpot: 0,
        sumPTBet: 0,
        sumPTComm: 0,
        sumPTPayout: 0,
        sumPTJackpot: 0,
        sumPTAdjustment: 0,
        sumUplineBet: 0,
        sumUplineComm: 0,
        sumUplinePayout: 0,
        sumUplineAdjustment: 0,
        sumUplineJackpot: 0,
        sumTotalAmount: 0,
        sumTotalDownline: 0,
        sumTotalPT: 0,
        sumTotalUpline: 0,
        columnName: 'MemberId,LoginUsername,TotalBet,TotalComm,TotalPayout,TotalAdjustment,TotalJackpot,TotalAmount,DownlineBet,DownlineComm,DownlinePayout,DownlineAdjustment,DownlineJackpot,TotalDownline,PTBet,PTComm,PTPayout,PTAdjustment,PTJackpot,TotalPT,UplineBet,UplineComm,UplinePayout,UplineAdjustment,UplineJackpot,TotalUpline',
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
                let fromDate = moment().subtract(60, 'days').format('YYYY-MM-DD');
                let toDate = moment().format('YYYY-MM-DD');
                const params = {
                    table_name: this.$parent.vwName,
                    column_name: this.$parent.columnName,
                    custom_filter: (this.$parent.filter === '' ? `${this.$parent.userId},'${fromDate} 00:00:00.000', '${toDate} 23:59:59.000', ${this.$parent.userId}` : this.$parent.filter),
                    sort_column: this.$parent.sortColumn,
                    page: this.page,
                    limit: this.limit,
                    orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
                    ascending: this.orderBy['ascending'] ? 1 : 0,
                    customQueries: this.customQueries,
                };
                //console.log(params)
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
                    this.$parent.sumTotalBet = this.$parent.sumTotalComm = this.$parent.sumTotalPayout = this.$parent.sumTotalAdjustment = this.$parent.sumTotalJackpot = 0;
                    this.$parent.sumDownlineBet = this.$parent.sumDownlineComm = this.$parent.sumDownlinePayout = this.$parent.sumDownlineAdjustment = this.$parent.sumDownlineJackpot = 0;
                    this.$parent.sumPTBet = this.$parent.sumPTComm = this.$parent.sumPTPayout = this.$parent.sumPTJackpot = this.$parent.sumPTAdjustment = 0;
                    this.$parent.sumUplineBet = this.$parent.sumUplineComm = this.$parent.sumUplinePayout = this.$parent.sumUplineAdjustment = this.$parent.sumUplineJackpot = 0;
                    this.$parent.sumTotalAmount = this.$parent.sumTotalDownline = this.$parent.sumTotalPT = this.$parent.sumTotalUpline = 0;
                    for (let i=0; i<data.length; i++)
                    {
                        this.$parent.sumTotalBet += parseFloat(data[i].TotalBet.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalComm += parseFloat(data[i].TotalComm.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalPayout += parseFloat(data[i].TotalPayout.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalAdjustment += parseFloat(data[i].TotalAdjustment.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalJackpot += parseFloat(data[i].TotalJackpot.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumDownlineBet += parseFloat(data[i].DownlineBet.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumDownlineComm += parseFloat(data[i].DownlineComm.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumDownlinePayout += parseFloat(data[i].DownlinePayout.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumDownlineAdjustment += parseFloat(data[i].DownlineAdjustment.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumDownlineJackpot += parseFloat(data[i].DownlineJackpot.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumPTBet += parseFloat(data[i].PTBet.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumPTComm += parseFloat(data[i].PTComm.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumPTPayout += parseFloat(data[i].PTPayout.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumPTJackpot += parseFloat(data[i].PTAdjustment.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumPTAdjustment += parseFloat(data[i].PTJackpot.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumUplineBet += parseFloat(data[i].UplineBet.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumUplineComm += parseFloat(data[i].UplineComm.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumUplinePayout += parseFloat(data[i].UplinePayout.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumUplineAdjustment += parseFloat(data[i].UplineAdjustment.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumUplineJackpot += parseFloat(data[i].UplineJackpot.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalAmount += parseFloat(data[i].TotalAmount.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalDownline += parseFloat(data[i].TotalDownline.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalPT += parseFloat(data[i].TotalPT.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalUpline += parseFloat(data[i].TotalUpline.replace(/[^\d\.\-]/g, ""));
                    }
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
        // userDetail(memberid) {
        //     this.isLoading = true;
        //     //console.log(memberid);
        //     document.querySelector('#myModal').showModal();
        //     axios.get(`${baseUrl}/API/GetUserDetail`,{
        //         params: {
        //             memberId: memberid,
        //         },
        //     })
        //     .then(response => {
        //         this.isLoading = false;
        //         this.memberlist = response.data;
        //     })
        //     .catch(error => {
        //         this.isLoading = false;
        //         console.log(error)
        //     })
        // },
        userDetail(memberid) {
            this.isLoading = true;

            Promise.all([
                axios.get(`${baseUrl}/API/GetUserDetail`, { params: { memberId: memberid } }),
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
            console.log("onSearch");
            this.isLoading = true;
            this.filter = "";
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;

            if(this.$refs.datepickerfromdate.fromDate != null && this.$refs.datepickertodate.toDate != null){
                this.filter = `${this.userId},'${fromDate} 00:00:00.000', '${toDate} 23:59:59.000', ${this.userId}`;
            }
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.username = '';
            this.downline = '';
            this.fromDate = '';
            this.toDate = '';

            this.$refs.datepickerfromdate.resetDate();
            this.$refs.datepickertodate.resetDate2();

            this.filter = '';
            const today = new Date();
            const fromDate = new Date(today);
            fromDate.setDate(fromDate.getDate() - 180);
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

        moneyFormat(price, sign = '') {
            if (price == null) return { value: sign + "0.00", class: '' };
        
            const numericValue = parseFloat(String(price).replace(/,/g, ''));
            const colorClass = numericValue < 0 ? 'text-red' : '';
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
            const absoluteValue = Math.abs(truncatedValue).toString();
            const [integerPart, decimalPart = ''] = absoluteValue.split('.');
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

        maskFirstHalf(text, maskChar = '*') {
            if (!text) return '';

            const len = text.length;
            let keep = 0;

            if (len >= 6) {
                keep = 4;
            } else if (len > 2) {
                keep = 2;
            } else if (len === 2) {
                keep = 1;
            } else {
                keep = 0;
            }

            return maskChar.repeat(6) + text.slice(-keep);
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
        
    }
});