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
        memberlist:[],
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_igGame',
        sortColumn: 'IGameId',
        filter: '',
        columnName: 'IGameId,Name,Descr,StakeMin,StakeMax,IsActive',
        options: {
            headings: headings,
            sortable: ['IGameId'],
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
                    columns: [
                        {
                            name: 'StakeMin',
                            title: 'StakeMin',
                            formatter: (value, row) => {
                                const formattedValue = parseFloat(value);
                                return formattedValue.toString();
                            },
                        },
                      ],               
                };
                if (this.$parent.columnName.includes('StakeMin')) {
                    params.formatter = this.formatStakeMin;
                }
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
            formatStakeMin(value, row) {
                const stakeMinNumber = Number(value);
                return stakeMinNumber.toFixed(8);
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
        redirectToEditPage(iGameId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/GameSetting/Edit/' + iGameId, '_blank');
            this.isLoading = false;
        },
        redirectToPresetPage(iGameId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/GameSetting/Preset/' + iGameId, '_blank');
            this.isLoading = false;
        },
        onSearch() {
            this.isLoading = true;
            this.filter = "";
            this.gameName = this.$refs.gameName.value;
            this.isActive = this.$refs.isActive.value;

            if(this.gameName) {
                this.filter +=  ` AND [Name]='${this.gameName}'`;
            }
            if(this.isActive) {
                this.filter +=  ` AND [IsActive]='${this.isActive}'`;
            }

            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
        resetFilters() {
            this.isLoading = true;
            this.gameName = '';
            this.isActive = '';

            this.$refs.gameName.value = '';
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
        removeStakeMin(StakeMin) {
            return StakeMin.replace(/\.?0+$/, '');
        },
        removeStakeMax(StakeMax) {
            return StakeMax.replace(/\.?0+$/, '');
        },
        
    }
});