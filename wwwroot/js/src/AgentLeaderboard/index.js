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

//const headings = JSON.parse(document.getElementById('headings').value);

const app = new Vue({
    el: '#app',

    created() {
        console.log('created');
        //this.comColumns();
    },

    mounted() {
        const today = new Date();
        // const fromDate = moment().startOf('month').format('YYYY-MM-DD');  
        // const toDate = moment().endOf('month').format('YYYY-MM-DD');  
        // this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
        // this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);
        // this.fromDate = fromDate;
        // this.toDate = toDate;
    },
    components: {
        'clip-loader': ClipLoader,
        // 
        
        'currencytable': Currencytable,
        'dialog2': Dialog2,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        walletId:memberIdFromController,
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

    },
    methods: {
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