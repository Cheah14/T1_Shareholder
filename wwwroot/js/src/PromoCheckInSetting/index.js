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
        vwName: 'vwBO_PromoCheckInSetting',
        sortColumn: 'DayNumber',
        filter: '',
        columnName: 'DayNumber,RewardMethod,Reward,RewardValue,GiftName,ImageUrl,Descr',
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
            this.daynumber = this.$refs.daynumber.value;
            this.rewardmethod = this.$refs.rewardmethod.value;
            
            if(this.daynumber) {
               this.filter +=  ` AND [DayNumber]='${this.daynumber}'`;
            }
            if(this.rewardmethod) {
                this.filter +=  ` AND [RewardMethod]='${this.rewardmethod}'`;
            }
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.daynumber = '';
            this.rewardmethod = '';

            this.$refs.daynumber.value = '';
            this.$refs.rewardmethod.value = '';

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
        redirectToEditPage(SpinId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/PromoCheckInSetting/Edit/' + SpinId, '_blank');
            this.isLoading = false;
        },

        moneyFormat(price, sign = '') {
            if (price == null) return { value: sign + "0.00", class: '' }; 
        
            const numericValue = parseFloat(String(price).replace(/,/g, ''));
            const colorClass = numericValue < 0 ? 'text-red' : '';
            const truncatedValue = Math.trunc(Math.abs(numericValue) * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toString().split('.');
            const paddedDecimalPart = decimalPart.padEnd(2, '0');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
        
            let returnValue = `${formattedInteger}.${paddedDecimalPart}`;
    
            if (numericValue < 0) {
                returnValue = '-' + returnValue;
            }
        
            return {
                value: sign + returnValue,
                class: colorClass
            };
        },
    }
});