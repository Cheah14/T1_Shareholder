import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';

Vue.use(ServerTable, {}, false, 'bootstrap4');
Vue.use(VueAxios, axios);

const app = new Vue({
    el: '#app',

    created() {
    },

    mounted() {
    },

    components: {
        'clip-loader': ClipLoader,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
    },

    methods: {
        getPLColor(gameProfitAndLoss) {
            if (gameProfitAndLoss > 0) {
                return 'black';
            } 
            else if(gameProfitAndLoss < 0) {
                return 'red';
            }
            else{
                return 'black';
            }
        },
    }
});