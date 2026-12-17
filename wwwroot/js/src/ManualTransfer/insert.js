import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import Multiselect from 'vue-multiselect';
import 'vue-multiselect/dist/vue-multiselect.min.css';
import ClipLoader from '../../VueComponents/Loading.vue';
import Currencytable from '../../VueComponents/Currencytable';
import swal from 'sweetalert';

Vue.use(ServerTable, {}, false, 'bootstrap4');
Vue.use(VueAxios, axios);

const app = new Vue({
    el: '#app',
    
    components: {
        Multiselect,
        'clip-loader': ClipLoader,
        'currencytable': Currencytable,
    },
    
    mounted() {
        let HMemberIdObj = document.getElementById('HMemberId');
            if (HMemberIdObj)
            {
                this.MemberId = HMemberIdObj.value;
            };
        this.isLoading = true;
        setTimeout(() => {
            this.isLoading = false;
        }, 500); 
        let UserIdObj = document.getElementById('UserId');
        if (UserIdObj)
        {
            this.UserId = UserIdObj.value;
        };
        this.isLoading = true;
        setTimeout(() => {
            this.isLoading = false;
            this.searchUserWallet(this.UserId);
        }, 500); 

        console.log('mounted');
        const urlParams = new URLSearchParams(window.location.search);
        const type = urlParams.get('type');
        if (type === '-') {
            this.selectedManualType = '-';
        }
    },
      
    created() {
        this.searchUsername();
    },
    
    data: {
        memberlist: [],
        memberlist2: [],
        memberId:"",
    },

    data() {
        return {
            MemberId: '',
            value: [],
            options: [],
            isLoading: false,
            selectedManualType: '+', 
            Model: {
                WalletBalance: 0, 
                TotalAsset: 0,
            },
            RefNo: '',
            searchTimer: null,
            search:'',
            items:[],
            memberlist:[],
            memberlist: {  
                memberbalanceModel: [],
            },
            memberlist2: {  
                memberbalanceModel: [],
            },
            UserId:'',
        }
    },

    watch: {
        value: function (newVal) {
            if (newVal) {
            const memberId = newVal.memberId;
            this.loadMemberDetails(newVal.memberId);
            //console.log(memberId);
            axios.get(`/ManualTransfer/GetMemberWalletBalance?memberId=${memberId}`)
                .then(response => {
                const walletBalance = response.data.memberBalanceModel[0];              ;
                this.Model.TotalAsset = walletBalance.totalAsset;
                this.Model.CurrencyName = walletBalance.currencyName;
                //console.log(walletBalance);
                //console.log(this.Model.TotalAsset);
                //console.log(this.Model.CurrencyName);
                })
                .catch(error => {
                console.error('Error fetching wallet balance:', error);
                });
            }
        },
        UserId: function (newVal, oldVal) {
            if (newVal !== oldVal) {
                this.searchUserWallet(newVal);
            }
        },
    },

    methods: {
        loadMemberDetails(memberId) {
            this.isLoading = true;
            //console.log(memberid);
            //document.querySelector('#myModal').showModal();
            axios.get(`${baseUrl}/API/GetMemberDetail`,{
                params: {
                    memberId: memberId,
                },
            })
            .then(response => {
                this.isLoading = false;
                this.memberlist = response.data;
                
            })
            .catch(error => {
                this.isLoading = false;
                console.log(error)
            })
        },
        searchUsername() {    
            //console.log(this.memberId)
            axios.get('/ManualTransfer/GetUsername')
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
            
                axios.get('/ManualTransfer/GetUsername2', {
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
        onSubmit(e) {
            if (document.getElementById('myForm').checkValidity()) {
                swal({
                    title: localizedTitle,
                    text: localizedText,
                    icon: 'warning',
                    buttons: true,
                    dangerMode: true,
                })
                .then((willsubmit) => {
                    if (willsubmit) {
                    let input = document.createElement("input");
                    document.getElementById("myForm").appendChild(input);
                    document.querySelector('#myForm').submit();
                    }
                });
            }
        },

        searchUserWallet(UserId) {
            this.isLoading = true;
            //console.log(this.UserId);
            //document.querySelector('#myModal').showModal();
            axios.get(`${baseUrl}/API/GetUserDetail`,{
                params: {
                memberId: UserId,
                },
            })
            .then(response => {
                this.isLoading = false;
                this.memberlist2 = response.data;
                //console.log(response.data);
            })
            .catch(error => {
                this.isLoading = false;
                console.log(error)
            })
        },
    },

})