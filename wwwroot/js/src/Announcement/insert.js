import { ServerTable, ClientTable } from 'vue-tables-2';
import VueAxios from 'vue-axios';
import axios from 'axios';
import VDialog from '../../VueComponents/Dialog.vue'
import DateSelecterMessage from '../../VueComponents/DateSelecterMessage.vue';
import Multiselect from 'vue-multiselect';
import 'vue-multiselect/dist/vue-multiselect.min.css';
import ClipLoader from '../../VueComponents/Loading.vue';

Vue.use(ServerTable);
Vue.use(VueAxios, axios);

const app = new Vue({
    el: '#app',

    components: {
        'date-select-message': DateSelecterMessage,
        Multiselect,
        'clip-loader': ClipLoader,
    },
    mounted(){
        this.isLoading = true;
            setTimeout(() => {
            this.isLoading = false;
        }, 500); 
    },
    created() {
    },
    data () {
        return {
            MemberId: '',
            value: [],
            options: [],
            isLoading: false,
            encodedContent: '',
            search:'',
            searchTimer: null,
        }
    },
        
    methods: {
    },
    
})