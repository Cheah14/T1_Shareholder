import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import DatePickerFromDate from '../../VueComponents/DatePickerFromDate.vue';
import DatePickerToDate from '../../VueComponents/DatePickerToDate.vue';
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
        this.resetFilters(); 
        this.resetFilters();
    },

    components: {
        'clip-loader': ClipLoader,
        'date-picker-from-date': DatePickerFromDate,
        'date-picker-to-date': DatePickerToDate,
        'currencytable': Currencytable,
        'dialog2': Dialog2,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        memberlist: {},
        memberId:"",
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_BonusCommissionDetails',
        sortColumn: 'MemberId',
        filter: '',
        columnName: 'BCommissionId,MemberId,LoginUsername,ProductName,CurrencyName,ReferralName,Level,WinLoss,WinLossCommission',
        options: {
            headings: headings,
            sortable: [],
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
        userDetail(memberid) {
            this.isLoading = true;
            //console.log(memberid);
            document.querySelector('#myModal').showModal();
            axios.get(`${baseUrl}/API/GetMemberDetail`,{
                params: {
                    memberId: memberid,
                },
            })
            .then(response => {
                this.isLoading = false;
                this.memberlist = response.data;
                //console.log(response.data);
            })
            .catch(error => {
                this.isLoading = false;
                console.log(error)
            })
        },

        onSearch() {
            this.isLoading = true;
            this.filter = "";
            this.loginUsername = this.$refs.loginUsername.value;
            this.referralRank = this.$refs.referralRank.value;
            this.bCommissionId = this.$refs.bCommissionId.value;
            this.level = this.$refs.level.value;

            if(this.loginUsername) {
                this.filter += ` AND [LoginUsername] LIKE '%${this.loginUsername}%'`;
            }
            if(this.referralRank) {
                this.filter +=  ` AND [ReferralRank]='${this.referralRank}'`;
            }
            if(this.bCommissionId) {
                this.filter +=  ` AND [BCommissionId]='${this.bCommissionId}'`;
            }
            if(this.level) {
                this.filter +=  ` AND [Level]='${this.level}'`;
            }
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.loginUsername = '';
            this.referralRank = '';
            this.level = '';

            this.$refs.loginUsername.value = '';
            this.$refs.referralRank.value = '';
            this.$refs.level.value = '';

            this.filter = '';
            this.isLoading = false;
            this.onSearch2();
            this.$refs.datatable.refresh();
        },
        onSearch2() {
            this.isLoading = true;
            this.filter = "";
            this.bCommissionId = this.$refs.bCommissionId.value;
            
            //console.log('ownDirectUpline in onSearch2:', this.ownDirectUpline);
        
            if (this.bCommissionId) {
                this.filter += `AND [BCommissionId]='${this.bCommissionId}'`;
            }
        
            //console.log('filter:', this.filter);
            
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
               
        removeWinLoss(WinLoss) {
            return WinLoss.replace(/\.?0+$/, '');
        },
        removeWinLossCommission(WinLossCommission) {
            return WinLossCommission.replace(/\.?0+$/, '');
        },

    }
});