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
        let HMemberIdObj = document.getElementById('HMemberId');
        if (HMemberIdObj)
        {
            this.MemberId = HMemberIdObj.value;
        };
        this.isLoading = true;
        setTimeout(() => {
            this.isLoading = false;
            this.toggleDiv(); 
            window.addEventListener("load", toggleDiv);
        }, 500); 
    },
    created() {
        this.searchUsername();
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
        searchUsername() {
            axios.get('/MessageSetting/GetUsername')
                .then(response => { 
                    this.options = response.data.map(item => ({ name: item.loginUsername, memberId: item.memberId }));
                    if (this.MemberId !== 0) {
                        const preselectedOption = this.options.find(option => option.memberId === parseInt(this.MemberId));
                        this.value = preselectedOption ? preselectedOption : null;
                    }
                })
                .catch(error => {
                console.error('Error searching usernames:', error);
            });
        },

        searchChange(search) {
            if (this.searchTimer) {
                clearTimeout(this.searchTimer);
            }
            this.searchTimer = setTimeout(() => {
                this.isLoading = true;
                axios.get('/MessageSetting/GetUsername2', {
                    params: {
                        searchQuery: search,
                    },
                })
                .then((response) => {
                    this.options = response.data.map((item) => ({ name: item.loginUsername, memberId: item.memberId }));
                    if (this.MemberId !== 0) {
                        const preselectedOption = this.options.find((option) => option.memberId === parseInt(this.MemberId));
                    }
                    this.isLoading = false;
                })
                .catch((error) => {
                    console.error('Error fetching data:', error);
                    this.isLoading = false;
                });
            }, 1000); 
        },

        toggleDiv() {
            var selectElement = document.getElementById("_MessageType");
            var inputDiv = document.getElementById("inputDiv");
            var inputDiv2 = document.getElementById("inputDiv2");
            
            if (selectElement.value === "P") {
                inputDiv.style.display = "block";
                inputDiv2.style.display = "block";           
            } else {
                inputDiv.style.display = "none";
                inputDiv2.style.display = "none";
            }          
        },
    },
      
    computed: {
        multiselectPlaceholder() {
            if (this.value && this.value.length > 0) {
                return this.value;
            } else {
                return 'Select one or Search for Username';
            }
        },
    },    
})