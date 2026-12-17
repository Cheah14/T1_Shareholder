import { ServerTable, ClientTable } from 'vue-tables-2';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import axios from 'axios';
import VDialog from '../../VueComponents/Dialog.vue'
import DatePicker from '../../VueComponents/DatePicker.vue'
import SearchList from '../../VueComponents/SearchList.vue'
import ReportTableDash from '../../VueComponents/ReportTableDashboard';
import ClipLoader from '../../VueComponents/Loading.vue';

Vue.use(ServerTable);
Vue.use(VueAxios, axios);

const app = new Vue({
    el: '#app',

    components: {
        'date-picker': DatePicker,
        'search-list': SearchList,
        'reporttabledash': ReportTableDash,
        'clip-loader': ClipLoader,
    },
    created() {

    },
    mounted() {
        this.getSearch();
    },

    
    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        
    },
    data() {
        return {
            modelData: {},
            isLoading: false,
            BASE_URL: baseUrl,
        };
    },

    methods: {
        onClick() {
            this.$refs.datatable.onSearch();
        },
        getSearch() {
            this.isLoading = true;

            axios.get(`${baseUrl}/Home/GetTotalData`, {
                params: {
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
    },
});