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
        //this.comColumns();
    },

    mounted() {
        const today = new Date(); // JavaScript Date object
        this.toDate = today;

        // Set the datepicker value to today
        if (this.$refs.datepickertodate && typeof this.$refs.datepickertodate.setDefaultDateValues === 'function') {
            this.$refs.datepickertodate.setDefaultDateValues(today, today);
        }

        // Fetch today’s summary
        const formattedDate = moment(today).format('YYYY-MM-DD');
        this.fetchSummary(formattedDate);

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
        fromDate: '',
        toDate: '',
        summary: {
            DateActiveUser: 0,
            NewRegister: 0,
            TotalDeposit: 0,
            TotalWithdraw: 0,
            NetCashFlow: 0,
            Bonus: 0,
            RebateCost: 0,
            TotalGGR: 0,
            NetRevenue: 0
        },
    },

    methods: {
        fetchSummary(date) {
        this.isLoading = true;

        axios.get(`${baseUrl}/API/SearchList_SP`, {
            params: {
                table_name: 'spBO_ReportPlatformDailyOverallPerformance',
                column_name: 'Date,DateActiveUser,NewRegister,TotalDeposit,TotalWithdraw,NetCashFlow,Bonus,RebateCost,TotalGGR,NetRevenue',
                page: 1,
                limit: 1,
                custom_filter: `'${date}','${date}'`
            }
        })
        .then(response => {
            const data = JSON.parse(response.data.data);

            if (data && data.length > 0) {
                const row = data[0];

                this.summary = {
                    DateActiveUser: row.DateActiveUser || 0,
                    NewRegister: row.NewRegister || 0,
                    TotalDeposit: row.TotalDeposit || 0,
                    TotalWithdraw: row.TotalWithdraw || 0,
                    NetCashFlow: row.NetCashFlow || 0,
                    Bonus: row.Bonus || 0,
                    RebateCost: row.RebateCost || 0,
                    TotalGGR: row.TotalGGR || 0,
                    NetRevenue: row.NetRevenue || 0
                };
            }

            this.isLoading = false;
        })
        .catch(error => {
            console.log(error);
            this.isLoading = false;
        });
        },
        onSearch() {
            const datePickerTo = this.$refs.datepickertodate;

            if (!datePickerTo || !datePickerTo.toDate) {
                alert("Please select a valid date!");
                return;
            }

            const formattedDate = moment(datePickerTo.toDate).format('YYYY-MM-DD');
            this.fetchSummary(formattedDate);
        },

 
        resetFilters() {
            const today = new Date();
            this.toDate = today;

            if (this.$refs.datepickertodate && typeof this.$refs.datepickertodate.setDefaultDateValues === 'function') {
                this.$refs.datepickertodate.setDefaultDateValues(today, today);
            }

            const formattedDate = moment(today).format('YYYY-MM-DD');
            this.fetchSummary(formattedDate);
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
    
    },
    
});