import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import DatePickerFromDate from '../../VueComponents/DatePickerFromDate.vue';
import DatePickerToDate from '../../VueComponents/DatePickerToDate.vue';
import DatePickerFromDate2 from '../../VueComponents/DatePickerFromDate2.vue';
import DatePickerToDate2 from '../../VueComponents/DatePickerToDate2.vue';
import Currencytable from '../../VueComponents/Currencytable';
import Dialog2 from '../../VueComponents/Dialog2';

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
        'date-picker-from-date': DatePickerFromDate,
        'date-picker-to-date': DatePickerToDate,
        'date-picker-from-date2': DatePickerFromDate2,
        'date-picker-to-date2': DatePickerToDate2,
        'currencytable': Currencytable,
        'dialog2': Dialog2,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        memberlist:{},
        memberId:"",
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_TransRequestDeposit',
        sortColumn: 'DateCreate',
        filter: '',
        columnName: 'MemberId,LoginUsername,TRequestId,DateCreate,CurrencyName,Amount,Rate,ConvertRateAmount,VerifyBy,Date_Verify,Remark_Verify,StatusDescr,CurrencyConvert',
        options: {
            headings: headings,
            sortable: ['MemberId'],
            filterable: [],
            //EDITABLE TEXT OPTIONS:
            texts: {
                count: localizedText1,
                noResults: localizedText2,
            },
            customFilters: [],
            perPageValues: [], 
            requestFunction: function (data) {
                this.$parent.isLoading = true;
                const params = {
                    table_name: this.$parent.vwName,
                    column_name: this.$parent.columnName,
                    custom_filter: this.$parent.filter,
                    sort_column: this.$parent.sortColumn,
                    page: this.page,
                    limit: this.limit,
                    orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
                    ascending: this.orderBy['descending'] ? 1 : 0,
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
        userDetail(memberid) {
            this.isLoading = true;
            document.querySelector('#myModal').showModal();
            axios.get(`${baseUrl}/API/GetMemberDetail`,{
                params: {
                    memberId: memberid,
                },
            })
        .then(response => {
            this.isLoading = false;
            this.memberlist = response.data;
           
        })
        .catch(error => {
            this.isLoading = false;
            console.log(error)
        })
        },
        redirectToEditPage(TRequestId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/Transfer/DepositDetail/' + TRequestId, '_blank');
            this.isLoading = false;
        },
        onSearch() { 
            this.isLoading = true;
            this.filter = "";
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;
            let fromDate2 = this.$refs.datepickerfromdate2.fromDate2;
            let toDate2 =  this.$refs.datepickertodate2.toDate2;
            this.loginUsername = this.$refs.loginUsername.value;
            this.tRequestId = this.$refs.tRequestId.value;
            this.status = this.$refs.status.value;
            
            if(this.$refs.datepickerfromdate.fromDate != null && this.$refs.datepickertodate.toDate != null){
                this.filter = `[dateCreate]>='${fromDate} 00:00:00.000' AND [dateCreate]<='${toDate} 23:59:59.000'`;
            }
            else if(this.$refs.datepickerfromdate2.fromDate2 != null && this.$refs.datepickertodate2.toDate2 != null){
                this.filter = `[date_Verify]>='${fromDate2} 00:00:00.000' AND [date_Verify]<='${toDate2} 23:59:59.000'`;
            }
            else {
                this.filter = ''; 
              }
            if(this.loginUsername) {
                this.filter += ` AND [LoginUsername] LIKE '%${this.loginUsername}%'`;
            }
            if(this.tRequestId) {
                this.filter +=  ` AND [TRequestId]='${this.tRequestId}'`;
            }
            if(this.status) {
                this.filter +=  ` AND [Status]='${this.status}'`;
            }
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.loginUsername = '';
            this.tRequestId = '';
            this.dateCreate = '';
            this.date_Verify = '';
            this.status = '';
            this.fromDate = '';
            this.toDate = '';
            this.fromDate2 = '';
            this.toDate2 = '';

            this.$refs.loginUsername.value = '';
            this.$refs.tRequestId.value = '';
            this.$refs.status.value = '';
            this.$refs.datepickerfromdate.resetDate();
            this.$refs.datepickertodate.resetDate2();
            this.$refs.datepickerfromdate2.resetDate();
            this.$refs.datepickertodate2.resetDate2();

            this.filter = '';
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
        getStatusColor(StatusDescr) {
            if (StatusDescr === 'Approved') {
                return 'green';
            }
            else if (StatusDescr === 'Pending') {
                return 'orange';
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
        removeAmount(Amount) {
            return Amount.replace(/\.?0+$/, '');
        },  
        removeConvertRateAmount(ConvertRateAmount) {
            return ConvertRateAmount.replace(/\.?0+$/, '');
        },
        removeRate(Rate) {
            return Rate.replace(/\.?0+$/, '');
        }, 
    }
});