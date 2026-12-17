import { ServerTable, ClientTable } from 'vue-tables-2';
import VueAxios from 'vue-axios';
import axios from 'axios';
import VDialog from '../../VueComponents/Dialog.vue'
import DateSelecterMessage from '../../VueComponents/DateSelecterMessage.vue';
import DateSelecterDynamic from '../../VueComponents/DateSelecterDynamic.vue';
import DateRangePicker from '../../VueComponents/DatePickerBeginEnd.vue';
import Multiselect from 'vue-multiselect';
import 'vue-multiselect/dist/vue-multiselect.min.css';
import ClipLoader from '../../VueComponents/Loading.vue';

Vue.use(ServerTable);
Vue.use(VueAxios, axios);

const app = new Vue({
    el: '#app',

    components: {
        'date-range-picker': DateRangePicker,
        'date-selecter-dynamic': DateSelecterDynamic,
        'date-select-message': DateSelecterMessage,
        Multiselect,
        'clip-loader': ClipLoader,
    },
    mounted(){
        document.getElementById("app").style.display = "block";

            // Start loader
            this.isLoading = true;

            // Simulate initialization (or do real async work)
            setTimeout(() => {
                this.isLoading = false; // stop loader when all is ready
            }, 500); // replace 500ms with real init completion if needed
    },
    created() {
        window.app = this;

        window.startLoading = () => {
            this.isLoading = true;
        };

        window.stopLoading = () => {
            this.isLoading = false;
        };
    },
    data () {
        return {
            MemberId: '',
            value: [],
            options: [],
            isLoading: true, 
            encodedContent: '',
            search:'',
            searchTimer: null,
            ValidBegin: '', 
            ValidEnd: '', 
            DisplayBegin: '', 
            DisplayEnd: ''
        }
    },
        
    methods: {
    },
    
})