import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';

Vue.use(ServerTable, {}, false, 'bootstrap4');
Vue.use(VueAxios, axios);

const headings = JSON.parse(document.getElementById('headings').value);

const app = new Vue({
    el: '#app',

    created() {
        console.log('created');
        this.comColumns();
    },

    mounted() {
        console.log('mounted');
    },

    components: {
        'clip-loader': ClipLoader,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_MemberWalletSetting',
        sortColumn: 'WBankId',
        filter: '',
        columnName: 'WBankId,CurrencyName,WalletModeName,Name,FeeModeDescr,FeeValue,MINWithdrawal,MAXWithdrawal,MINDeposit,MAXDeposit,IsActive,VerifyURL' ,
        options: {
            headings: headings,
            sortable: ['WBankId'],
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
                    ascending: this.orderBy['ascending'] ? 1 : 0,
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
                const data = JSON.parse(resp.data.data);
                return {
                    data: (isObjectEmpty(data) || resp.data.data.length === 4) ? [] : data,
                    count: resp.data.count
                }
            }
        },

    },

    methods: {
        comColumns(is_action = false, hiddenColumns = []) {
            let columnNameArr = this.columnName.split(',');
            if (is_action) {
                columnNameArr.push('Actions');
            }
            hiddenColumns.forEach(column => {
                const columnIndex = columnNameArr.indexOf(column);
                if (columnIndex !== -1) {
                    columnNameArr.splice(columnIndex, 1); 
                }
            });
            return columnNameArr;
        },
        handleSelectChange(selectedValue) {
            if (this.$refs.datatable) {
                this.$refs.datatable.setLimit(parseInt(selectedValue));
            }
        },
        onSearch() {
            this.isLoading = true;
            this.filter = "";
            this.name = this.$refs.name.value;
            this.feeMode = this.$refs.feeMode.value;
            this.mINWithdrawal = this.$refs.mINWithdrawal.value;
            this.mAXWithdrawal = this.$refs.mAXWithdrawal.value;
            this.mINDeposit = this.$refs.mINDeposit.value;
            this.mAXDeposit = this.$refs.mAXDeposit.value;
            this.walletMode = this.$refs.walletMode.value;
            this.isActive = this.$refs.isActive.value;

            if(this.name) {
                this.filter +=  ` AND [CurrencyName]='${this.name}'`;
            }
            if(this.feeMode) {
                this.filter +=  ` AND [FeeMode]='${this.feeMode}'`;
            }
            if(this.mINWithdrawal) {
                this.filter +=  ` AND [MINWithdrawal]='${this.mINWithdrawal}'`;
            }
            if(this.mAXWithdrawal) {
                this.filter +=  ` AND [MAXWithdrawal]='${this.mAXWithdrawal}'`;
            }
            if(this.mINDeposit) {
                this.filter +=  ` AND [MINDeposit]='${this.mINDeposit}'`;
            }
            if(this.mAXDeposit) {
                this.filter +=  ` AND [MAXDeposit]='${this.mAXDeposit}'`;
            }
            if(this.walletMode) {
                this.filter +=  ` AND [WalletMode]='${this.walletMode}'`;
            }
            if(this.isActive) {
                this.filter +=  ` AND [IsActive]='${this.isActive}'`;
            }

            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.name = '';
            this.feeMode = '';
            this.mINWithdrawal = '';
            this.mAXWithdrawal = '';
            this.mINDeposit = '';
            this.mAXDeposit = '';
            this.walletMode = '';
            this.isActive = '';

            this.$refs.name.value = '';
            this.$refs.feeMode.value = '';
            this.$refs.mINWithdrawal.value = '';
            this.$refs.mAXWithdrawal.value = '';
            this.$refs.mINDeposit.value = '';
            this.$refs.mAXDeposit.value = '';
            this.$refs.walletMode.value = '';
            this.$refs.isActive.value = '';

            this.filter = '';
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
        getStatusColor(IsActive) {
            if (IsActive === 'True') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getStatusText(IsActive) {
            if (IsActive === 'True') {
                return 'Active';
            } else {
                return 'Inactive';
            }
        },
        redirectToEditPage(WBankId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/MemberWalletSetting/Edit/' + WBankId, '_blank');
            this.isLoading = false;
        },
        removeFeeValue(FeeValue) {
            return FeeValue.replace(/\.?0+$/, '');
        },
        removeMINWithdrawal(MINWithdrawal) {
            return MINWithdrawal.replace(/\.?0+$/, '');
        },
        removeMAXWithdrawal(MAXWithdrawal) {
            return MAXWithdrawal.replace(/\.?0+$/, '');
        },
        removeMINDeposit(MINDeposit) {
            return MINDeposit.replace(/\.?0+$/, '');
        },
        removeMAXDeposit(MAXDeposit) {
            return MAXDeposit.replace(/\.?0+$/, '');
        },
    }
});