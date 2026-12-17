import { ServerTable, ClientTable } from 'vue-tables-2';
import VueAxios from 'vue-axios';
import axios from 'axios';
import VDialog from '../../VueComponents/Dialog.vue'
import DateSelecterMember from '../../VueComponents/DateSelecterMember.vue';
import ClipLoader from '../../VueComponents/Loading.vue';

Vue.use(ServerTable);
Vue.use(VueAxios, axios);

const app = new Vue({
    el: '#app',

    created() {
   
    },

    mounted() {
      
    },

    components: {
        'date-select': DateSelecterMember,
        'clip-loader': ClipLoader,
    },

    data: {
        isLoading: false,
    },
   
    methods: {

    },


})