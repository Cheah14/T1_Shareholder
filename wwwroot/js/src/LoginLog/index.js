import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import DatePickerFromDate from '../../VueComponents/DatePickerFromDate.vue';
import DatePickerToDate from '../../VueComponents/DatePickerToDate.vue';
import Currencytable from '../../VueComponents/Currencytable';
import Dialog2 from '../../VueComponents/Dialog2';
import moment from 'moment';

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
        const fromDate = moment().startOf('month').format('YYYY-MM-DD');  
        const toDate = moment().endOf('month').format('YYYY-MM-DD');  
        this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
        this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);
        this.fromDate = fromDate;
        this.toDate = toDate;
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
        memberlogin: [],
        memberwallet: [],
        memberId:"",
        createbyId:memberIdFromController,
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_MemberSession',
        sortColumn: 'Date',
        filter: '',
        fromDate: '',
        toDate: '',
        columnName: 'MemberId,LoginUsername,Date,RemoteIPAddr,RemoteAgent,RemoteLocation,RemoteCordinate,RemoteTimezone,RemoteISP',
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
                    createbyId: this.$parent.createbyId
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
        // userDetail(memberid) {
        //     this.isLoading = true;
        //     //console.log(memberid);
        //     document.querySelector('#myModal').showModal();
        //     axios.get(`${baseUrl}/API/GetMemberDetail`,{
        //         params: {
        //             memberId: memberid,
        //         },
        //     })
        //     .then(response => {
        //         this.isLoading = false;
        //         this.memberlist = response.data;
               
        //     })
        //     .catch(error => {
        //         this.isLoading = false;
        //         console.log(error)
        //     })
        // },
        userDetail(memberid) {
            this.isLoading = true;

            Promise.all([
                axios.get(`${baseUrl}/API/GetMemberDetail2`, { params: { memberId: memberid } }),
                axios.get(`${baseUrl}/API/GetMemberSession`, { params: { memberId: memberid } })
            ])
            .then(([detailResponse, loginResponse]) => {
                this.memberlist = detailResponse.data;
                this.memberlogin = loginResponse.data;
                //console.log('Member Detail Response:', detailResponse);
                // ✅ Move showModal here — after data is ready
                this.$nextTick(() => {
                    const dialogEl = document.querySelector('#myModal');
                    if (dialogEl && typeof dialogEl.showModal === "function") {
                        dialogEl.showModal();
                    }
                });
            })
            .catch(error => {
                console.error(error);
            })
            .finally(() => {
                this.isLoading = false;
            });
        },
        onSearch() {
            this.isLoading = true;
            this.filter = "";
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;
            this.loginUserName = this.$refs.loginUserName.value;
            this.remoteIPAddr = this.$refs.remoteIPAddr.value;
            this.remoteAgent = this.$refs.remoteAgent.value;
            this.remoteLocation = this.$refs.remoteLocation.value;
            this.remoteCordinate = this.$refs.remoteCordinate.value;
            this.remoteTimezone = this.$refs.remoteTimezone.value;
            this.remoteISP = this.$refs.remoteISP.value;

            if(this.$refs.datepickerfromdate.fromDate != null && this.$refs.datepickertodate.toDate != null){
                this.filter = `[Date]>='${fromDate} 00:00:00.000' AND [Date]<='${toDate} 23:59:59.000'`;
            }
            if(this.loginUserName) {
                this.filter += ` AND [LoginUsername] LIKE '%${this.loginUserName}%'`;
                
            }
            if(this.remoteIPAddr) {
                this.filter +=  ` AND [RemoteIPAddr]='${this.remoteIPAddr}'`;
            }
            if(this.remoteAgent) {
                this.filter +=  ` AND [RemoteAgent]='${this.remoteAgent}'`;
            }
            if(this.remoteLocation) {
                this.filter +=  ` AND [RemoteLocation]='${this.remoteLocation}'`;
            }
            if(this.remoteCordinate) {
                this.filter +=  ` AND [RemoteCordinate]='${this.remoteCordinate}'`;
            }
            if(this.remoteTimezone) {
                this.filter +=  ` AND [RemoteTimezone]='${this.remoteTimezone}'`;
            }
            if(this.remoteISP) {
                this.filter +=  ` AND [RemoteISP]='${this.remoteISP}'`;
            }

            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.loginUserName = '';
            this.remoteIPAddr = '';
            this.remoteAgent = '';
            this.remoteLocation = '';
            this.remoteCordinate = '';
            this.remoteTimezone = '';
            this.remoteISP = '';
            this.status = '';
            this.fromDate = '';
            this.toDate = '';
            this.date = '';

            this.$refs.loginUserName.value = '';
            this.$refs.remoteIPAddr.value = '';
            this.$refs.remoteAgent.value = '';
            this.$refs.remoteLocation.value = '';
            this.$refs.remoteCordinate.value = '';
            this.$refs.remoteTimezone.value = '';
            this.$refs.remoteISP.value = '';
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
        getStatusColor(status) {
            if (status === 'A') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getStatusText(status) {
            if (status === 'A') {
                return 'Active';
            } else {
                return 'Inactive';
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