import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import DatePickerFromDate from '../../VueComponents/DatePickerFromDate.vue';
import DatePickerToDate from '../../VueComponents/DatePickerToDate.vue';
import ReportTable from '../../VueComponents/ReportTable';
import PopUpCurrencyNOID from '../../VueComponents/PopUpCurrencyNOID.vue';
import Currencytable from '../../VueComponents/Currencytable';

Vue.use(ServerTable, {}, false, 'bootstrap4');
Vue.use(VueAxios, axios);

const app = new Vue({
    el: '#app',

    created() {
        console.log('created');
    },

    mounted() {
        console.log('mounted');
        this.getSearch();
        const today = new Date();
        const fromDate = new Date(today);
        fromDate.setDate(fromDate.getDate() - 30);
        this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
        this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);
    },

    components: {
        'clip-loader': ClipLoader,
        'date-picker-from-date': DatePickerFromDate,
        'date-picker-to-date': DatePickerToDate,
        'reporttable': ReportTable,
        'pop-up-currency-noid': PopUpCurrencyNOID,
        'currencytable': Currencytable,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        memberlist: [],
        
    },
    data() {
        return {
            modelData: {},
            isLoading: false,
        };
    },

    methods: {
        getSearch() {
            this.isLoading = true;
            const today = new Date();
            const fromDate = new Date(today);
            fromDate.setDate(fromDate.getDate() - 30);
            this.fromDate = fromDate;
            this.toDate = today;
            axios.get(`${baseUrl}/GlobalReport/GetTotalData`, {
                params: {
                    fromDate: fromDate,
                    toDate: this.toDate
                }
            })
            .then(response => {
                this.modelData = response.data;
                this.isLoading = false;
            })
            .catch(error => {
                console.error('Error:', error);
                this.isLoading = false;
            });
        },
        onSearch() {
            this.isLoading = true;
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;
            axios.get(`${baseUrl}/GlobalReport/GetDateRange`, {
                params: {
                    fromDate: fromDate,
                    toDate: toDate
                }
            })
            .then(response => {
                this.modelData = response.data;
                //console.log('Parent component modelData updated:', this.modelData);
                this.isLoading = false;
            })
            .catch(error => {
                console.error('Error:', error);
                this.isLoading = false;
            });
        },
        resetFilters(){
            this.isLoading = true;
            const today = new Date();
            const fromDate = new Date(today);
            fromDate.setDate(fromDate.getDate() - 30);
            this.fromDate = fromDate;
            this.toDate = today;
            axios.get(`${baseUrl}/GlobalReport/GetTotalData`, {
                params: {
                    fromDate: fromDate,
                    toDate: this.toDate
                }
            })
            .then(response => {
                this.modelData = response.data;
                this.fromDate = '';
                this.toDate = '';
                this.$refs.datepickerfromdate.resetDate();
                this.$refs.datepickertodate.resetDate2();
                const today = new Date();
                const fromDate = new Date(today);
                fromDate.setDate(fromDate.getDate() - 30);
                this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
                this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);
                this.isLoading = false;
            })
            .catch(error => {
                console.error('Error:', error);
                this.isLoading = false;
            });
        }
        
    }
});