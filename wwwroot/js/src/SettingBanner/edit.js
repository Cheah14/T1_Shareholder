import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import DateSelecterDynamic from '../../VueComponents/DateSelecterDynamic.vue';
import DateSelecterMessage from '../../VueComponents/DateSelecterMessage.vue';
import ClipLoader from '../../VueComponents/Loading.vue';

Vue.use(ServerTable, {}, false, 'bootstrap4');
Vue.use(VueAxios, axios);

const app = new Vue({
    el: '#app',

    created() {
        console.log('created');
    },

    mounted() {
        console.log('mounted');
        
    },

    components: {
        'date-selecter-dynamic': DateSelecterDynamic,
        'date-select-message': DateSelecterMessage,
        'clip-loader': ClipLoader,
    },

    data () {
        return {
            value: [],
            DateBegin: 'DateBegin', 
            DateEnd: 'DateEnd', 
        }
    },

    methods: {

    },

})