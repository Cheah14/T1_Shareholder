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
        BASE_URL: baseUrl,
    },

    methods: {
        redirectToPresetPage(event, IGameId) {
            event.preventDefault();
            this.isLoading = true;
            window.location.href = this.BASE_URL + '/GameSetting/Preset/' + IGameId;
            this.isLoading = false;
        },
     
    },

})