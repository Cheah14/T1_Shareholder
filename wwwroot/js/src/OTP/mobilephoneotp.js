import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import DatePickerFromDate from '../../VueComponents/DatePickerFromDate.vue';
import DatePickerToDate from '../../VueComponents/DatePickerToDate.vue';
import DatePickerCombine from '../../VueComponents/DatePickerCombine';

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
        'date-picker-from-date': DatePickerFromDate,
        'date-picker-to-date': DatePickerToDate,
        'date-picker-combine': DatePickerCombine,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        // VueServerTable Property Start Here
        vwName: 'vwBO_OTP_Mobile',
        sortColumn: 'OTPMobileId',
        filter: '',
        columnName: 'OTPMobileId,MobileNo,Code,DateIssue,DateExpiry,DateVerify,Remark,ClientIdentifier,IPv4Nums,Status,ReqCount,RespCount',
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
            //let fromDate = this.$refs.datepickerfromdate.fromDate;
            //let toDate =  this.$refs.datepickertodate.toDate;
            this.mobileno = this.$refs.mobileno.value;
            this.status = this.$refs.status.value;
            const picker = this.$refs.datepicker;
            const fromDate = picker.fromDate;
            const toDate = picker.toDate;

            if (fromDate && toDate) {
                this.filter = `[DateIssue]>='${fromDate} 00:00:00.000' 
                                AND [DateIssue]<='${toDate} 23:59:59.000'`;
            }
            // if(this.$refs.datepickerfromdate.fromDate != null && this.$refs.datepickertodate.toDate != null){
            //     this.filter = `[DateIssue]>='${fromDate} 00:00:00.000' AND [DateIssue]<='${toDate} 23:59:59.000'`;
            // }
            if(this.mobileno) {
               this.filter +=  ` AND [MobileNo]='${this.mobileno}'`;
            }
            if(this.status) {
                this.filter +=  ` AND [Status]='${this.status}'`;
            }
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.mobileno = '';
            this.status = '';
            this.fromDate = '';
            this.toDate = '';

            this.$refs.mobileno.value = '';
            this.$refs.status.value = '';
            //this.$refs.datepickerfromdate.resetDate();
            //this.$refs.datepickertodate.resetDate2();
            this.$refs.datepicker.reset();

            this.filter = '';
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
        getStatusColor(IsActive) {
            if (IsActive == 'A') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getStatusText(IsActive) {
            if (IsActive == 'A') {
                return 'Active';
            } else {
                return 'Inactive';
            }
        },
        redirectToEditPage(SpinId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/OTP/OTPMobileEdit/' + SpinId, '_blank');
            this.isLoading = false;
        },
    }
});