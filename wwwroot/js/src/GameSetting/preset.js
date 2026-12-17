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
        this.comColumns();
    },

    mounted() {
        this.iGameId = this.$refs.iGameId.value;
        this.resetFilters(); 
        this.resetFilters();
    },

    components: {
        'clip-loader': ClipLoader,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        memberlist:[],
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_igGamePreset',
        sortColumn: 'IOResultId',
        filter: '',
        columnName: 'IOResultId,IGameId,GameName,FollowingRound,DateCreate,Status,LogByName',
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
                    ascending: this.orderBy['ascending'] ? 1 : 0,
                    customQueries: this.customQueries,   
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
            },
        },
    },

    methods: {
        comColumns(is_action = false, hiddenColumn = '') {
            let columnNameArr = this.columnName.split(',');
            if (is_action) {
                columnNameArr.push('Actions');
            }
            if (hiddenColumn === 'IGameId') {
                const memberIndex = columnNameArr.indexOf('IGameId');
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
        redirectToAddNewPage(IOResultId, IGameId) {
            this.isLoading = true;
            //console.log('IOResultId:', IOResultId);
            console.log('IOResultId:', IOResultId); 
            console.log('IGameId:', IGameId); 
            window.open(`${this.BASE_URL}/GameSetting/AdvancedInsert/${IOResultId}?gameid=${IGameId}`, '_blank');
            this.isLoading = false;
        },
        redirectToAdvancedDetailsPage(IOResultId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/GameSetting/Advanced/' + IOResultId, '_blank');
            this.isLoading = false;
        },
        onSearch2() {
            this.isLoading = true;
            this.filter = "";
            this.iGameId = this.$refs.iGameId.value;

            if(this.iGameId) {
                this.filter +=  ` AND [IGameId]='${this.iGameId}'`;
            }

            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
        resetFilters() {
            this.isLoading = true;
           
            this.filter = '';
            this.isLoading = false;
            this.onSearch2();
            this.$refs.datatable.refresh();
        },    
        getStatusColor(Status) {
            if (Status === 'A') {
                return 'green';
            } else {
                return 'red';
            }
        },

        
    }
});