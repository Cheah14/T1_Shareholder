import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue'; 
import Dialog from '../../VueComponents/Dialog.vue';

Vue.use(ServerTable, {}, false, 'bootstrap4');
Vue.use(VueAxios, axios);

const app = new Vue({
    el: '#app',

    created() {
        console.log('created');
    },

    mounted() {
        console.log('mounted');
        this.isLoading = true;
            setTimeout(() => {
            this.isLoading = false;
        }, 500); 
    },
    
    components: {
        'clip-loader': ClipLoader,
        //'dialog': Dialog,
    },

    data: {
        isLoading: true,
      
    },

    methods: {
     
    },

})