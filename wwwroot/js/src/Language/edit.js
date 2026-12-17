import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';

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

    data: {
      
    },

    methods: {
        
    }, 

})