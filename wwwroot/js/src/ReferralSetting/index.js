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
        vwName: 'vwBOffice_ReferralRank',
        sortColumn: 'ReferralRank',
        filter: '',
        columnName: 'ReferralRank,Name,Req_ReferralCnt,Req_DownlineCnt,Req_ActiveAccountOnly,L1_Rate,L2_Rate,L3_Rate,IsActive',
        options: {
            headings: headings,
            sortable: ['ReferralRank'],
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
            this.isActive = this.$refs.isActive.value;

            if(this.name) {
                this.filter += ` AND [Name] LIKE '%${this.name}%'`;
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
            this.isActive = '';

            this.$refs.name.value = '';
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
        getStatusColor2(Req_ActiveAccountOnly) {
            if (Req_ActiveAccountOnly === 'True') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getStatusText2(Req_ActiveAccountOnly) {
            if (Req_ActiveAccountOnly === 'True') {
                return 'Active';
            } else {
                return 'Inactive';
            }
        },

        redirectToEditPage(ReferralRank) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/ReferralSetting/Edit/' + ReferralRank, '_blank');
            this.isLoading = false;
        },
        removeRefLevel1(RefLevel1) {
            return RefLevel1.replace(/\.?0+$/, '');
        },
        removeRefLevel2(RefLevel2) {
            return RefLevel2.replace(/\.?0+$/, '');
        },
        removeRefLevel3(RefLevel3) {
            return RefLevel3.replace(/\.?0+$/, '');
        },
        removeSlotLevel1(SlotLevel1) {
            return SlotLevel1.replace(/\.?0+$/, '');
        },
        removeSlotLevel2(SlotLevel2) {
            return SlotLevel2.replace(/\.?0+$/, '');
        },
        removeSlotLevel3(SlotLevel3) {
            return SlotLevel3.replace(/\.?0+$/, '');
        },

    },

    
})
