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
        vwName: 'vwBOffice_GameVendor',
        sortColumn: 'GVendorId',
        filter: '',
        columnName: 'GVendorId,GameProviderName,Code,Name,Descr,ImageThumb,UrlWebsite,_DisplayMode,DisplayModeDescr,Priority,IsMaintenance,IsActive',
        options: {
            headings: headings,
            sortable: ['GVendorId'],
            filterable: [],
            perPage: 50,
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
                    columns: [],               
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
            this.displayMode = this.$refs.displayMode.value;
            this.isMaintenance = this.$refs.isMaintenance.value;
            this.isActive = this.$refs.isActive.value;
            this.providerName = this.$refs.providerName.value;

            if(this.name) {
                this.filter +=  ` AND [Name]='${this.name}'`;
            }
            if(this.providerName) {
                this.filter +=  ` AND [GameProviderName]='${this.providerName}'`;
            }
            if(this.displayMode) {
                this.filter +=  ` AND [_DisplayMode]='${this.displayMode}'`;
            }
            if(this.isMaintenance) {
                this.filter +=  ` AND [IsMaintenance]='${this.isMaintenance}'`;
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
            this.displayMode = '';
            this.isMaintenance = '';
            this.isActive = '';
            this.providerName = '';

            this.$refs.name.value = '';
            this.$refs.providerName.value = '';
            this.$refs.displayMode.value = '';
            this.$refs.isMaintenance.value = '';
            this.$refs.isActive.value = '';

            this.filter = '';
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
        getStatusColor(IsMaintenance) {
            if (IsMaintenance === 'True') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getStatusText(IsMaintenance) {
            if (IsMaintenance === 'True') {
                return 'Active';
            } else {
                return 'Inactive';
            }
        },
        getStatusColor2(IsActive) {
            if (IsActive === 'True') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getStatusText2(IsActive) {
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

        updateDisplayModeDescr(row, value) {
            row._DisplayMode = value;
        },
        updateIsMaintenance(row, value) {
            row.IsMaintenance = value === '1' ? 'True' : 'False';
        },
        updateIsActive(row, value) {
            row.IsActive = value === '1' ? 'True' : 'False';
        },

        saveChange(gVendorId, _displayMode, priority, isMaintenance, isActive) {
            console.log('Saving changes for', gVendorId, _displayMode, priority, isMaintenance, isActive);
            axios.post(`${baseUrl}/GameVendor/Edit`, {
                GVendorId: parseInt(gVendorId),          
                _DisplayMode: _displayMode,      
                Priority: parseInt(priority),   
                IsMaintenance: isMaintenance === "True" ,      
                IsActive: isActive === "True"
            }, {
                headers: {
                    'Content-Type': 'application/json'
                }
            })
            .then(response => {
                if (response.data.success) {
                    location.reload();
                    //console.log("Save successful:", response.data);
                }
                else 
                {
                    location.reload();
                    //console.log("Save failed:", response.data);
                }
            })
            .catch(error => {
                console.error("Error saving:", error);
            });   
        },
        
    }
});