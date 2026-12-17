import { ServerTable, ClientTable } from 'vue-tables-2';
import VueAxios from 'vue-axios';
import axios from 'axios';
import VDialog from '../../VueComponents/Dialog.vue';
import SearchList from '../../VueComponents/SearchList.vue';

Vue.use(ServerTable);
Vue.use(VueAxios, axios);

const app = new Vue({
    el: '#app',

    components: {
        'search-list': SearchList
    },
    data: {

    },

    methods:{  
        
    },

})