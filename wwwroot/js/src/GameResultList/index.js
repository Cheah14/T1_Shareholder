import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import DatePickerFromDate from '../../VueComponents/DatePickerFromDate.vue';
import DatePickerToDate from '../../VueComponents/DatePickerToDate.vue';
import moment from 'moment';

Vue.use(ServerTable, {}, false, 'bootstrap4');
Vue.use(VueAxios, axios);

const headings = JSON.parse(document.getElementById('headings').value);

const app = new Vue({
    el: '#app',

    created() {
        this.comColumns();
        this.onSearch2();    
    },

    mounted() {
        const today = new Date();
        const fromDate = moment().startOf('month').format('YYYY-MM-DD');  
        const toDate = moment().format('YYYY-MM-DD');
        this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
        this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);
        this.fromDate = fromDate;
        this.toDate = toDate;
        this.onSearch2();
        console.log("Serach 2-mounted");     
    },

    components: {
        'clip-loader': ClipLoader,
        'date-picker-from-date': DatePickerFromDate,
        'date-picker-to-date': DatePickerToDate,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        memberlist:[],
        // VueServerTable Property Start Here
        vwName: 'vwBoffice_igRptGameRoundHistory',
        sortColumn: 'Date',
        filter: '',
        fromDate: '',
        toDate: '',
        columnName: 'GameId,GameName,RefNo,Date,Result,Payout,Status',
        options: {
            headings: headings,
            sortable: ['GameId'],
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
                let fromDate = moment().startOf('month').format('YYYY-MM-DD');  
                let toDate = moment().format('YYYY-MM-DD');
                const params = {
                    table_name: this.$parent.vwName,
                    column_name: this.$parent.columnName,
                    //custom_filter: this.$parent.filter,
                    custom_filter: (this.$parent.filter === ''
                        ? [
                            `[Date]>='${fromDate} 00:00:00.000' AND [Date]<='${toDate} 23:59:59.000'`
                            
                        ].join(',') 
                        : this.$parent.filter),
                    sort_column: this.$parent.sortColumn,
                    page: this.page,
                    limit: this.limit,
                    orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
                    ascending: this.orderBy['descending'] ? 1 : 0,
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
        comColumns(is_action = false, hiddenColumn = []) {
            let columnNameArr = this.columnName.split(',');
            // if (is_action) {
            //     columnNameArr.push('Actions');
            // }
            if (hiddenColumn === 'GameId') {
                const memberIndex = columnNameArr.indexOf('GameId');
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

        onSearch2(){
            this.isLoading = true;
            this.filter = "";
            this.gameName = "Crash10";
            if(this.gameName) {
                this.filter +=  ` AND [GameName]='${this.gameName}' AND [Date]>='${this.fromDate} 00:00:00.000' AND [Date]<='${this.toDate} 23:59:59.000'`;
            }
            console.log(this.fromDate);
            console.log(this.toDate);
            this.isLoading = false;
            console.log("Serach 2");
        },
        onSearch() {
            this.isLoading = true;
            this.filter = "";
            this.gameName = this.$refs.gameName.value;
            this.refNo = this.$refs.refNo.value;
            this.status = this.$refs.status.value;
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;

            if(this.$refs.datepickerfromdate.fromDate != null && this.$refs.datepickertodate.toDate != null){
                this.filter = `[Date]>='${fromDate} 00:00:00.000' AND [Date]<='${toDate} 23:59:59.000'`;
            }
            if(this.gameName) {
                this.filter +=  ` AND [GameName]='${this.gameName}'`;
            }
            if(this.refNo) {
                this.filter +=  ` AND [RefNo]='${this.refNo}'`;
            }
            if(this.status) {
                this.filter +=  ` AND [Status]='${this.status}'`;
            }
   
            this.isLoading = false;
            this.$refs.datatable.refresh();
            console.log("Serach 1");
        },

        resetFilters() {
            this.isLoading = true;
            this.gameName = '';
            this.refNo = '';
            this.status = '';
            this.fromDate = '';
            this.toDate = '';

            this.$refs.gameName.value = '';
            this.$refs.refNo.value = '';
            this.$refs.status.value = '';
            this.$refs.datepickerfromdate.resetDate();
            this.$refs.datepickertodate.resetDate2();
            
            this.filter = '';
            const today = new Date();
            const fromDate = moment().startOf('month');
            this.$refs.datepickerfromdate.setDefaultDateValues(fromDate.toDate(), today);
            this.$refs.datepickertodate.setDefaultDateValues(fromDate.toDate(), today);
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        getStatusColor(Status) {
            if (Status === 'P') {
                return 'green';
            }
            else if(Status === 'C') {
                return 'red';
            }
            else if(Status === 'O') {
                return 'orange';
            }
            else if(Status === 'R') {
                return 'blue';
            }
            else {
                return 'black';
            }
        },
        getStatusText(Status) {
            if (Status === 'P') {
                return 'Payout';
            }
            else if(Status === 'C') {
                return 'Close';
            }
            else if(Status === 'O') {
                return 'Open';
            }
            else if(Status === 'R') {
                return 'Result';
            }
            else {
                return 'Cancel';
            }
        },
        removePayout(Payout) {
            return Payout.replace(/\.?0+$/, '');
        },
        dateChange(value) {
            const DATE_FORMAT = 'YYYY-MM-DD 00:00:00.000'; // Replace with your date format
            const DATE_FORMAT2 = 'YYYY-MM-DD 23:59:59.000';
      
            let fromDate = '';
            let toDate = '';
      
            if (value === '0') { 
              fromDate = moment().format(DATE_FORMAT);
              toDate = moment().format(DATE_FORMAT2);
            } else if (value === '-1') { 
              fromDate = moment().subtract(1, 'days').format(DATE_FORMAT);
              toDate = moment().subtract(1, 'days').format(DATE_FORMAT2);
            } else if (value === '7') { 
              fromDate = moment().startOf('week').format(DATE_FORMAT);
              toDate = moment().endOf('week').format(DATE_FORMAT2);
            } else if (value === '-7') {
              fromDate = moment().subtract(1, 'weeks').startOf('week').format(DATE_FORMAT);
              toDate = moment().subtract(1, 'weeks').endOf('week').format(DATE_FORMAT2);
            } else if (value === '30') { 
              fromDate = moment().startOf('month').format(DATE_FORMAT);
              toDate = moment().endOf('month').format(DATE_FORMAT2);
            } else if (value === '-30') {
              fromDate = moment().subtract(1, 'months').startOf('month').format(DATE_FORMAT);
              toDate = moment().subtract(1, 'months').endOf('month').format(DATE_FORMAT2);
            } else {
              Toastr('error', 'Invalid date selection.');
              return false;
            }
            // console.log(fromDate);
            // console.log(toDate);
            this.$refs.datepickerfromdate.setSelectFromDateValues(fromDate);
            this.$refs.datepickertodate.setSelectToDateValues(toDate);
        },
    }
});