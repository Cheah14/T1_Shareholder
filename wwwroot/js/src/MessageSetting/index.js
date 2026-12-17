import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import DatePickerFromDate from '../../VueComponents/DatePickerFromDate.vue';
import DatePickerToDate from '../../VueComponents/DatePickerToDate.vue';
import Currencytable from '../../VueComponents/Currencytable';
import Dialog2 from '../../VueComponents/Dialog2';
import DatePickerCombine from '../../VueComponents/DatePickerCombine';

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
        'date-picker-combine': DatePickerCombine,
    },

    data: {
        memberlist: {},
        memberId:"",
        memberwallet: [],
        BASE_URL: baseUrl,
        isLoading: false,
        content:'@Model.Content',
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_MessageSetting',
        sortColumn: 'MessageId',
        filter: '',
        columnName: 'MessageId,MemberId,LoginUsername,MessageDescr,DatePublish,Title0,StatusDescr',
        //Content0
        options: {
            headings: headings,
            sortable: ['MessageId'],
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
            },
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
            this._messageType = this.$refs._messageType.value;
            this.loginUsername = this.$refs.loginUsername.value;
            this.title = this.$refs.title.value;
            this.status = this.$refs.status.value;
            const picker = this.$refs.datepicker;
            const fromDate = picker.fromDate;
            const toDate = picker.toDate;

            if (fromDate && toDate) {
                this.filter = `[DatePublish]>='${fromDate} 00:00:00.000' 
                                AND [DatePublish]<='${toDate} 23:59:59.000'`;
            }
            // if(this.$refs.datepickerfromdate.fromDate != null && this.$refs.datepickertodate.toDate != null){
            //     this.filter = `[DatePublish]>='${fromDate} 00:00:00.000' AND [DatePublish]<='${toDate} 23:59:59.000'`;
            // }
            if(this._messageType) {
                this.filter +=  ` AND [_MessageType]='${this._messageType}'`;
            }
            if(this.loginUsername) {
                this.filter += ` AND [LoginUsername] LIKE '%${this.loginUsername}%'`;
            }
            if(this.title) {
                this.filter += ` AND [Title0] LIKE '%${this.title}%'`;
            }
            if(this.status) {
                this.filter +=  ` AND [Status]='${this.status}'`;
            }

            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this._messageType = '';
            this.loginUsername = '';
            this.title = '';
            this.status = '';
            this.fromDate = '';
            this.toDate = '';

            this.$refs._messageType.value = '';
            this.$refs.loginUsername.value = '';
            this.$refs.title.value = '';
            this.$refs.status.value = '';
            //this.$refs.datepickerfromdate.resetDate();
            //this.$refs.datepickertodate.resetDate2();
            this.$refs.datepicker.reset();
        
            this.filter = '';
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
        getStatusText(LoginUsername) {
            if (LoginUsername === '') {
                return 'All Member';
            } else {
                return LoginUsername;
            }
        },
        getStatusColor(statusDescr) {
            if (statusDescr === 'Active') {
                return 'green';
            } else {
                return 'red';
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
        redirectToInsertPage() {
            this.isLoading = true;
            window.open(this.BASE_URL + '/MessageSetting/Insert/' , '_blank');
            this.isLoading = false;
        },
        redirectToEditPage(MessageId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/MessageSetting/Edit/' + MessageId, '_blank');
            this.isLoading = false;
        },
       
        decodeContent(encodedContent) {
            return he.decode(he.decode(encodedContent || ''));
        },
        
    },

    computed: {
        decodedData() {
            const doubleDecodedContent = this.decodeContent(this.content);
            return [{ content: doubleDecodedContent }]; 
        }
    },
   
});
