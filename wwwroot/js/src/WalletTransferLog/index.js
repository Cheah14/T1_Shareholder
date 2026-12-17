import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import DatePickerFromDate from '../../VueComponents/DatePickerFromDate.vue';
import DatePickerToDate from '../../VueComponents/DatePickerToDate.vue';
import DatePickerFromDate2 from '../../VueComponents/DatePickerFromDate2.vue';
import DatePickerToDate2 from '../../VueComponents/DatePickerToDate2.vue';
import Currencytable from '../../VueComponents/Currencytable';
import Dialog2 from '../../VueComponents/Dialog2';
import Swal from 'sweetalert2';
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
        'date-picker-from-date2': DatePickerFromDate2,
        'date-picker-to-date2': DatePickerToDate2,
        'currencytable': Currencytable,
        'dialog2': Dialog2,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        userId: CurrentUserId,
        memberId:"",
        loginUserName:"",
        fullName:"",
        accTypeDescr:"",
        accModeDescr:"",
        status:"",
        dateLastLogin:"",
        dateRegister:"",
        referralCode:"",
        memberRank:"",
        directUpline:"",
        recentActiveIP:"",
        registerIP:"",
        memberlist: {},
        memberwallet: [],
        adjustmentValues: {},
        m:"",
        l:"",
        member: {},
        // VueServerTable Property Start Here
        //vwName: 'vwBOffice_WalletTransferLog',
        vwName: 'spBO_ReportWalletTransfer',
        sortColumn: 'TransId',
        filter: '',
        fromDate: '',
        toDate: '',
        isLoading: false,
        isStartSearch: false,
        columnName: 'TransId,DateCreate,TransTypeDescr,CurrencyName,Amount,SenderUsername,SenderAccTypeDescr,SenderBalBefore,SenderBalAfter,ReceiverUsername,ReceiverAccTypeDescr,ReceiverBalBefore,ReceiverBalAfter',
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
                let fromDate = moment().startOf('month').format('YYYY-MM-DD');  
                let toDate = moment().format('YYYY-MM-DD');
                const params = {
                    table_name: this.$parent.vwName,
                    column_name: this.$parent.columnName,
                    // custom_filter: this.$parent.filter,
                    //custom_filter: (this.$parent.filter === ''
                    //    ? [
                    //        `[DateCreate]>='${fromDate} 00:00:00.000' AND [DateCreate]<='${toDate} 23:59:59.000'`
                    //    ].join(',') 
                    //    : this.$parent.filter),
                    custom_filter: (this.$parent.filter === ''
                                    ? [
                                        `'${this.$parent.senderUsername || ''}'`,
                                        `'${this.$parent.receiverUsername || ''}'`,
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
                //console.log(data);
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
            if (is_action) {
                columnNameArr.push('Actions');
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
        },
        userDetail(memberid) {
            this.isLoading = true;
            //console.log(memberid);
            document.querySelector('#myModal').showModal();
            axios.get(`${baseUrl}/API/GetUserDetail`,{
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
        redirectToEditPage(memberId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/Agent/Edit/' + memberId, '_blank');
            this.isLoading = false;
          },
        
          onSearch() {
            this.isLoading = true;
            this.filter = "";

            this.senderUsername = this.$refs.senderUsername.value.trim();
            this.receiverUsername = this.$refs.receiverUsername.value.trim();
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;
            
            // ✅ NO trailing comma
            this.filter = [
                `'${this.senderUsername}'`,
                `'${this.receiverUsername}'`,
                `'${fromDate} 00:00:00.000'`,
                `'${toDate} 23:59:59.000'`,
                `${this.userId}`
            ].join(',');
            
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.senderUsername = '';
            this.receiverUsername = '';
            this.fromDate = '';
            this.toDate = '';

            this.$refs.senderUsername.value = '';
            this.$refs.receiverUsername.value = '';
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
        getStatusColor(statusDescr) {
            if (statusDescr === 'Active') {
                return 'green';
            } else {
                return 'red';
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
        // removeSenderBalBefore(SenderBalBefore) {
        //     const numericValue = parseFloat(SenderBalBefore);
        //     const truncatedValue = Math.trunc(numericValue * 100) / 100;
        //     return truncatedValue.toFixed(2);
        // },
        removeSenderBalBefore(SenderBalBefore) {
            const numericValue = parseFloat(SenderBalBefore);
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');
        
            return `${formattedInteger}.${paddedDecimalPart}`;
        },   
        // removeSenderBalAfter(SenderBalAfter) {
        //     const numericValue = parseFloat(SenderBalAfter);
        //     const truncatedValue = Math.trunc(numericValue * 100) / 100;
        //     return truncatedValue.toFixed(2);
        // }, 
        removeSenderBalAfter(SenderBalAfter) {
            const numericValue = parseFloat(SenderBalAfter);
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');
        
            return `${formattedInteger}.${paddedDecimalPart}`;
        },  
        // removeReceiverBalBefore(ReceiverBalBefore) {
        //     const numericValue = parseFloat(ReceiverBalBefore);
        //     const truncatedValue = Math.trunc(numericValue * 100) / 100;
        //     return truncatedValue.toFixed(2);
        // }, 
        removeReceiverBalBefore(ReceiverBalBefore) {
            const numericValue = parseFloat(String(ReceiverBalBefore).replace(/,/g, ''));
            //const numericValue = parseFloat(ReceiverBalBefore);
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');
        
            return `${formattedInteger}.${paddedDecimalPart}`;
        },  
        // removeReceiverBalAfter(ReceiverBalAfter) {
        //     const numericValue = parseFloat(ReceiverBalAfter);
        //     const truncatedValue = Math.trunc(numericValue * 100) / 100;
        //     return truncatedValue.toFixed(2);
        // },  
        removeReceiverBalAfter(ReceiverBalAfter) {
            const numericValue = parseFloat(String(ReceiverBalAfter).replace(/,/g, ''));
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