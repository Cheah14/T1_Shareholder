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
    },

    components: {
        'clip-loader': ClipLoader,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_MemberRank',
        sortColumn: 'Priority',
        filter: '',
        columnName: 'MemberRank,Name,Descr,LoyaltyPointRate,Req_SelfDepositAmt,Req_ReferralDepositAmt,Req_DownlineDepositAmt,Main_PeriodDurationDay,Main_AccumulateDepositAmt,Main_AccumulateTurnoverAmt,Limit_DailyWithdrawCnt,Limit_DailyWithdrawAmt,Limit_RescueBonusAmt,Limit_BirthdayBonusAmt,Priority,IsActive',
        options: {
            headings: headings,
            sortable: ['MemberRank'],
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
        // comColumns(is_action = false, additionalColumn = '') {
        //     let columnNameArr = this.columnName.split(',');
        //     if (is_action) {
        //         columnNameArr.push('Actions');
        //     }
        //     if (additionalColumn === 'MemberRank') {
        //         const currencyIndex = columnNameArr.indexOf('MemberRank');
        //         if (currencyIndex !== -1) {
        //             columnNameArr.splice(currencyIndex, 1); 
        //         }
        //     }
        //     return columnNameArr;
        // },
        comColumns(is_action = false, hiddenColumns = []) {
            let columnNameArr = this.columnName.split(',');
            if (is_action) {
                columnNameArr.unshift('Actions');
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
            if(this.name) {
                this.filter += ` AND [Name] LIKE '%${this.name}%'`;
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
            this.name = '';
            this.priority = '';
            this.isActive = '';

            this.$refs.name.value = '';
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
        redirectToEditPage(MemberRank,GCategoryId) {
            this.isLoading = true;
            //window.open(this.BASE_URL + '/MemberRank/Edit?id=' + encodeURIComponent(MemberRank) + '&gcategoryid=' + GCategoryId, '_blank');
            window.open(this.BASE_URL + '/MemberRank/Edit/' + MemberRank, '_blank');
            this.isLoading = false;
        },
        removeReq_SelfDepositAmt(Req_SelfDepositAmt) {
            return Req_SelfDepositAmt.replace(/\.?0+$/, '');
        },
        removeReq_ReferralDepositAmt(Req_ReferralDepositAmt) {
            return Req_ReferralDepositAmt.replace(/\.?0+$/, '');
        },
        removeReq_DownlineDepositAmt(Req_DownlineDepositAmt) {
            return Req_DownlineDepositAmt.replace(/\.?0+$/, '');
        },
        removeRate(Rate) {
            return Rate.replace(/\.?0+$/, '');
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