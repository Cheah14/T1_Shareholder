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
        vwName: 'vwBOffice_RiskTag',
        sortColumn: 'Priority',
        filter: '',
        columnName: 'RiskTag,Name,Descr,Priority,IsActive',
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
            this.risktag = this.$refs.risktag.value;
            this.priority = this.$refs.priority.value;
            this.isActive = this.$refs.isActive.value;
            
            if(this.priority>255){
                this.isLoading = false;
                return alert(Invalid_priority_number_lese);
            }
            if(this.priority<0){
                this.isLoading = false;
                return alert(Invalid_priority_number_greater);
            }
            if(this.risktag) {
               this.filter +=  ` AND [RiskTag]='${this.risktag}'`;
            }
            if(this.priority) {
                this.filter +=  ` AND [Priority]='${this.priority}'`;
            }
            if(this.isActive) {
                this.filter +=  ` AND [IsActive]='${this.isActive}'`;
            }
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.risktag = '';
            this.priority = '';
            this.isActive = '';

            this.$refs.risktag.value = '';
            this.$refs.priority.value = '';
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
        redirectToEditPage(RiskTag) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/RiskTag/Edit/' + RiskTag, '_blank');
            this.isLoading = false;
        },
        redirectToInsertPage() {
            this.isLoading = true;
            window.open(this.BASE_URL + '/RiskTag/Insert/' , '_blank');
            this.isLoading = false;
        },
    }
});