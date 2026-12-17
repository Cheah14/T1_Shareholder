import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import DatePickerFromDate from '../../VueComponents/DatePickerFromDate.vue';
import DatePickerToDate from '../../VueComponents/DatePickerToDate.vue';
import DatePickerFromDate2 from '../../VueComponents/DatePickerFromDate2.vue';
import DatePickerToDate2 from '../../VueComponents/DatePickerToDate2.vue';
import Currencytable from '../../VueComponents/Currencytable';
import Dialog2 from '../../VueComponents/Dialog2';

Vue.use(ServerTable, {}, false, 'bootstrap4');
Vue.use(VueAxios, axios);

const headings = JSON.parse(document.getElementById('headings').value);

const app = new Vue({
    el: '#app',

    created() {
        this.comColumns();
    },

    mounted() {
    },

    components: {
        'clip-loader': ClipLoader,
        'date-picker-from-date': DatePickerFromDate,
        'date-picker-to-date': DatePickerToDate,
        'date-picker-from-date2': DatePickerFromDate2,
        'date-picker-to-date2': DatePickerToDate2,
        'currencytable': Currencytable,
        'dialog2': Dialog2,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        memberlist: {},
        memberId:'',
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_WalletAddressDeposit',
        sortColumn: 'DateGenerate',
        filter: '',
        columnName: 'MemberId,LoginUsername,WalletTypeName,CurrencyName,Address',
        options: {
            headings: headings,
            sortable: ['MemberId'],
            filterable: [],
            //EDITABLE TEXT OPTIONS:
            texts: {
                count: localizedText1,
                noResults: localizedText2,
            },
            customFilters: [],
            perPageValues: [], 
            requestFunction: function (data) {
                // console.log(this.$parent.comColumns(true));
                this.$parent.isLoading = true;
                const params = {
                    table_name: this.$parent.vwName,
                    column_name: this.$parent.columnName,
                    custom_filter: this.$parent.filter,
                    sort_column: this.$parent.sortColumn,
                    page: this.page,
                    limit: this.limit,
                    orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
                    ascending: this.orderBy['descending'] ? 1 : 0,
                    customQueries: this.customQueries
                };
                return this.axios.get(`${baseUrl}/API/SearchList/`, {
                    params: params 
                }).catch(function (e) {
                    this.$parent.isLoading = false;
                    this.dispatch('error', e);
                }.bind(this));
            },
            responseAdapter: function(resp) {
                this.$parent.isLoading = false;
                //console.log(resp.data.data);
                const data = JSON.parse(resp.data.data);
                return {
                    data: (isObjectEmpty(data) || resp.data.data.length === 4) ? [] : data,
                    count: resp.data.count
                }
            }
        },

    },

    methods: {
        comColumns(is_action = false, hiddenColumn = '') {
            let columnNameArr = this.columnName.split(',');
            if (hiddenColumn === 'MemberId') {
                const memberIndex = columnNameArr.indexOf('MemberId');
                if (memberIndex !== -1) {
                    columnNameArr.splice(memberIndex, 1); 
                }
            }
            return columnNameArr;
        },
        handleSelectChange(selectedValue) {
            if (this.$refs.datatable) {
                this.$refs.datatable.setLimit(parseInt(selectedValue));
            }
        },
        userDetail(memberid) {
            this.isLoading = true;
            document.querySelector('#myModal').showModal();
            axios.get(`${baseUrl}/API/GetMemberDetail`,{
                params: {
                    memberId: memberid,
                },
            })
            .then(response => {
                this.isLoading = false;
                this.memberlist = response.data;
                console.log(this.memberlist);
            })
            .catch(error => {
                this.isLoading = false;
                console.log(error)
            })
        },
        getAddressUrl(address) {
            return `https://tronscan.org/#/address/${address}`;
        },

        getAddressUrl2(address) {
            return `https://bscscan.com/address/${address}`;
        },
        onSearch() {
            this.isLoading = true;
            this.filter = "";
            this.loginUsername = this.$refs.loginUsername.value;
            this.walletTypeName = this.$refs.walletTypeName.value;
            this.currencyName = this.$refs.currencyName.value;
            this.address = this.$refs.address.value;

            if(this.loginUsername) {
                this.filter +=  ` AND [LoginUsername]='${this.loginUsername}'`;
            }
            if(this.walletTypeName) {
                this.filter +=  ` AND [WalletTypeName]='${this.walletTypeName}'`;
            }
            if(this.currencyName) {
                this.filter +=  ` AND [CurrencyName]='${this.currencyName}'`;
            }
            if(this.address) {
                this.filter +=  ` AND [Address]='${this.address}'`;
            }

            this.isLoading = false;
            this.$refs.datatable.refresh();

        
        },

        resetFilters() {
            this.isLoading = true;
            this.loginUsername = '';
            this.walletTypeName = '';
            this.currencyName = '';
            this.address = '';

            this.$refs.loginUsername.value = '';
            this.$refs.walletTypeName.value = '';
            this.$refs.currencyName.value = '';
            this.$refs.address.value = '';

            this.filter = '';
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
        getStatusColor1(status) {
            if (status === 'A') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getStatusColor2(status) {
            if (status === 'A') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getEnable1(isEnableLogin) {
            if (isEnableLogin === true) {
                return 'green';
            } else {
                return 'red';
            }
        },   
        getEnable2(isEnableGame) {
            if (isEnableGame === true) {
                return 'green';
            } else {
                return 'red';
            }
        },    
        getEnable3(isEnableReferral) {
            if (isEnableReferral === true) {
                return 'green';
            } else {
                return 'red';
            }
        },        
      
    }
});