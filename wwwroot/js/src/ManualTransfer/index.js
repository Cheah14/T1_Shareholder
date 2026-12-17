import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import DatePickerFromDate from '../../VueComponents/DatePickerFromDate.vue';
import DatePickerToDate from '../../VueComponents/DatePickerToDate.vue';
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
        'currencytable': Currencytable,
        'dialog2': Dialog2,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        memberlist: {},
        memberId:"",
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_ManualTransfer',
        sortColumn: 'DateCreate',
        filter: '',
        columnName: 'MemberId,LoginUsername,AccTypeDescr,ManualType,Amount,CurrencyName,TransId,DateCreate,VerifyBy,Remark',
        options: {
            headings: headings,
            sortable: [],
            filterable: [],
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
                    ascending: this.orderBy['Descending'] ? 1 : 0,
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
                //console.log(resp.data.data);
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
            // if (is_action) {
            //     columnNameArr.push('Actions');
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
        userDetail(memberid) {
            this.isLoading = true;
            //console.log(memberid);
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
        onSearch() {
            this.isLoading = true;
            this.filter = "";
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;
            this.loginUserName = this.$refs.loginUserName.value;
            this.accTypeDescr = this.$refs.accTypeDescr.value;
            this.manualType = this.$refs.manualType.value;
            this.transId = this.$refs.transId.value;
            this.verifyBy = this.$refs.verifyBy.value;

            if(this.$refs.datepickerfromdate.fromDate != null && this.$refs.datepickertodate.toDate != null){
                this.filter = `[DateCreate]>='${fromDate} 00:00:00.000' AND [DateCreate]<='${toDate} 23:59:59.000'`;
            }
            if(this.loginUserName) {
                this.filter +=  ` AND [LoginUsername]='${this.loginUserName}'`;
            }
            if(this.accTypeDescr) {
                this.filter +=  ` AND [AccTypeDescr]='${this.accTypeDescr}'`;
            }
            if(this.manualType) {
                this.filter +=  ` AND [ManualType]='${this.manualType}'`;
            }
            if(this.transId) {
                this.filter +=  ` AND [TransId]='${this.transId}'`;
            }
            if(this.verifyBy) {
                this.filter +=  ` AND [VerifyBy]='${this.verifyBy}'`;
            }

            this.isLoading = false;
            this.$refs.datatable.refresh();
        
        },

        resetFilters() {
            this.isLoading = true;
            this.loginUserName = '';
            this.accTypeDescr = '';
            this.manualType = '';
            this.transId = '';
            this.verifyBy = '';
            this.fromDate = '';
            this.toDate = '';
            this.dateCreate = '';

            this.$refs.loginUserName.value = '';
            this.$refs.accTypeDescr.value = '';
            this.$refs.manualType.value = '';
            this.$refs.transId.value = '';
            this.$refs.verifyBy.value = '';
            this.$refs.datepickerfromdate.resetDate();
            this.$refs.datepickertodate.resetDate2();
        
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
      
      
    }
});