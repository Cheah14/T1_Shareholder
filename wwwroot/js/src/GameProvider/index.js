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
        vwName: 'vwBO_GameProviderVendorSummary',
        sortColumn: 'VendorCode',
        filter: '',
        columnName: 'GVendorId,Provider,VendorCode,VendorName,ImageThumb,Slot,Fish,Casino,Arcade,Card,Bingo,Virtual,Sports,CockFight,Lottery,IsMaintenance,IsActive',
        options: {
            headings: headings,
            sortable: ['VendorCode'],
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
        // redirectToEditPage(iGameId) {
        //     this.isLoading = true;
        //     window.open(this.BASE_URL + '/GameSetting/Edit/' + iGameId, '_blank');
        //     this.isLoading = false;
        // },
        // redirectToPresetPage(iGameId) {
        //     this.isLoading = true;
        //     window.open(this.BASE_URL + '/GameSetting/Preset/' + iGameId, '_blank');
        //     this.isLoading = false;
        // },
        onSearch() {
            this.isLoading = true;
            this.filter = "";
            this.gameProvider = this.$refs.gameProvider.value;
            this.isActive = this.$refs.isActive.value;

            if(this.gameProvider) {
                this.filter +=  ` AND [Provider]='${this.gameProvider}'`;
            }
            if(this.isActive) {
                this.filter +=  ` AND [IsActive]='${this.isActive}'`;
            }

            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
        resetFilters() {
            this.isLoading = true;
            this.gameProvider = '';
            this.isActive = '';

            this.$refs.gameProvider.value = '';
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
        updateIsActive(row, value) {
            row.IsActive = value === '1' ? 'True' : 'False';
        },
        updateIsMaintenance(row, value) {
            row.IsMaintenance = value === '1' ? 'True' : 'False';
        },
        saveChange(gVendorId, vendorCode, isMaintenance, isActive) {
            console.log('Saving changes for', gVendorId, vendorCode, isMaintenance, isActive);
            
            axios.post(`${baseUrl}/GameProvider/Edit`, {
                GVendorId: parseInt(gVendorId), 
                VendorCode: vendorCode,     
                IsMaintenance: isMaintenance === "True",  
                IsActive: isActive === "True"
            }, {
                headers: {
                    'Content-Type': 'application/json'
                }
            })
            .then(response => {
                if (response.data.success) {
                    location.reload();
                }
                else 
                {
                    location.reload();
                }
            })
            .catch(error => {
                console.error("Error saving:", error);
            });
        }
    }
});