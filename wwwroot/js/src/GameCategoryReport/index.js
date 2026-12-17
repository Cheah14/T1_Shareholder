import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import DatePickerFromDate from '../../VueComponents/DatePickerFromDate.vue';
import DatePickerToDate from '../../VueComponents/DatePickerToDate.vue';
import Currencytable from '../../VueComponents/Currencytable';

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
        const today = new Date();
        const fromDate = new Date(today);
        fromDate.setDate(fromDate.getDate() - 30);
        this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
        this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);
    },

    components: {
        'clip-loader': ClipLoader,
        'date-picker-from-date': DatePickerFromDate,
        'date-picker-to-date': DatePickerToDate,
        'currencytable': Currencytable,
    },

    data: {
        defaultToDate: null,
        defaultFromDate: null,
        BASE_URL: baseUrl,
        isLoading: false,
        memberlist: [],
        // VueServerTable Property Start Here
        vwName: 'spBoffice_GameCategorySummary',
        sortColumn: 'IGameId',
        filter: '',
        columnName: 'IGameId,Gamename,TotalGamePNL,TotalGamePNLRate,TotalGameBetting,TotalGameWinning,TotalOrder,TotalPeopleCount',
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
                return this.axios.get(`${baseUrl}/API/SearchList_StoredProcedure_GameCategoryReport`, {
                    params: params,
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
                    count: resp.data.count,
                }
            }
        },
    },

    methods: {
        comColumns(is_action = false, hiddenColumns = []) {
            let columnNameArr = this.columnName.split(',');
            // if (is_action) {
            //     columnNameArr.push('Actions');
            // }
            // if (hiddenColumn === 'MemberId') {
            //     const memberIndex = columnNameArr.indexOf('MemberId');
            //     if (memberIndex !== -1) {
            //     columnNameArr.splice(memberIndex, 1);
            //     }
            // }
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
            this.gameID = this.$refs.gameID.value;
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;

            if(this.$refs.datepickerfromdate.fromDate != null && this.$refs.datepickertodate.toDate != null){
                this.filter = `[fromDate]>='${fromDate} 00:00:00.000' AND [toDate]<='${toDate} 23:59:59.000'`;
            }
            if(this.gameID) {
                this.filter +=  ` AND [GameName]='${this.gameID}'`;
            }
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.gameID = '';
            this.fromDate = '';
            this.toDate = '';

            this.$refs.gameID.value = '';
            this.$refs.datepickerfromdate.resetDate();
            this.$refs.datepickertodate.resetDate2();

            this.filter = '';
            const today = new Date();
            const fromDate = new Date(today);
            fromDate.setDate(fromDate.getDate() - 30);
            this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
            this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
        getStatusColor1(status) {
            if (status === 'A') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getStatusColor2(status) {
            if (status === 'A') {
                return 'green';
            } else {
                return 'red';
            }
        },   
        getEnable1(isEnableLogin) {
            if (isEnableLogin === true) {
                return 'green';
            } else {
                return 'red';
            }
        },   
        getEnable2(isEnableGame) {
            if (isEnableGame === true) {
                return 'green';
            } else {
                return 'red';
            }
        },    
        getEnable3(isEnableReferral) {
            if (isEnableReferral === true) {
                return 'green';
            } else {
                return 'red';
            }
        },   
        removeTotalGamePNL(TotalGamePNL) {
            return TotalGamePNL.replace(/\.?0+$/, '');
        },
        removeTotalGamePNLRate(TotalGamePNLRate) {
            return TotalGamePNLRate.replace(/\.?0+$/, '');
        },
        removeTotalGameBetting(TotalGameBetting) {
            return TotalGameBetting.replace(/\.?0+$/, '');
        },
        removeTotalGameWinning(TotalGameWinning) {
            return TotalGameWinning.replace(/\.?0+$/, '');
        },
        getTotalGamePNL(TotalGamePNL) {
            if (TotalGamePNL > 0) {
                return 'black';
            } 
            else if(TotalGamePNL < 0) {
                return 'red';
            }
            else{
                return 'black';
            }
        },
        getTotalGamePNLRate(TotalGamePNLRate) {
            if (TotalGamePNLRate > 0) {
                return 'black';
            } 
            else if(TotalGamePNLRate < 0) {
                return 'red';
            }
            else{
                return 'black';
            }
        },      
    },
});