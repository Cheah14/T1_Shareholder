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
        memberId:'',
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_BankCardListing',
        sortColumn: 'MemberId',
        filter: '',
        columnName: 'MemberId,LoginUsername,FullName,BankName,AccNo,CurrencyName,LastTransAmt,LastTransDate,LogDate,Status',
        options: {
            headings: headings,
            sortable: ['MemberId'],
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
        comColumns(is_action = false, hiddenColumn = '') {
            let columnNameArr = this.columnName.split(',');
            // if (is_action) {
            //     columnNameArr.push('Actions');
            // }
            if (hiddenColumn === 'MemberId') {
                const memberIndex = columnNameArr.indexOf('MemberId');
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
            this.bankName = this.$refs.bankName.value;
            this.accNo = this.$refs.accNo.value;
            this.status = this.$refs.status.value;

            if(this.$refs.datepickerfromdate.fromDate != null && this.$refs.datepickertodate.toDate != null){
                this.filter = `[LastTransDate]>='${fromDate} 00:00:00.000' AND [LastTransDate]<='${toDate} 23:59:59.000'`;
            }
            if(this.loginUserName) {
              this.filter += ` AND [LoginUserName] LIKE '%${this.loginUserName}%'`;
            }
            if(this.bankName) {
                this.filter +=  ` AND [BankName]='${this.bankName}'`;
            }
            if(this.accNo) {
                this.filter +=  ` AND [AccNo]='${this.accNo}'`;
            }
            if(this.status) {
                this.filter +=  ` AND [Status]='${this.status}'`;
            }

            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.loginUserName = '';
            this.bankName = '';
            this.accNo = '';
            this.status = '';
            this.fromDate = '';
            this.toDate = '';
            this.dateLastLogin = '';

            this.$refs.loginUserName.value = '';
            this.$refs.bankName.value = '';
            this.$refs.accNo.value = '';
            this.$refs.status.value = '';
            this.$refs.datepickerfromdate.resetDate();
            this.$refs.datepickertodate.resetDate2();
        
            this.filter = '';
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
        getStatusColor(Status) {
            if (Status === 'A') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getStatusText(Status) {
            if (Status === 'A') {
                return 'Active';
            } else {
                return 'Inactive';
            }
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
        removeLastTransAmt(LastTransAmt) {
            return LastTransAmt.replace(/\.?0+$/, '');
        },      
    }
});