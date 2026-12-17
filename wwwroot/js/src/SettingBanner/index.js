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
        'date-picker-from-date2': DatePickerFromDate2,
        'date-picker-to-date2': DatePickerToDate2,
        'currencytable': Currencytable,
        'dialog2': Dialog2,
        'date-picker-combine': DatePickerCombine,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        memberId:"",
        loginUserName:"",
        fullName:"",
        accTypeDescr:"",
        accModeDescr:"",
        status:"",
        dateLastLogin:"",
        dateRegister:"",
        referralCode:"",
        memberRank:"",
        directUpline:"",
        recentActiveIP:"",
        registerIP:"",
        memberlist: {},
        memberwallet: [],
        m:"",
        l:"",
        member: {},
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_SettingBanner',
        sortColumn: 'Seq',
        filter: '',
        isLoading: false,
        isStartSearch: false,
        columnName: 'SettingBannerId,Language,LanguageName,Seq,ImageUrl,RedirectUrl,DateBegin,DateEnd,Status,StatusDescr',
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
                //console.log(data);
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
        handleSelectChange(selectedValue) {
            if (this.$refs.datatable) {
                this.$refs.datatable.setLimit(parseInt(selectedValue));
            }
            // console.log('Selected value:', selectedValue);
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
                //console.log(response.data);
            })
            .catch(error => {
                this.isLoading = false;
                console.log(error)
            })
        },
        redirectToEditPage(settingBannerId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/SettingBanner/Edit/' + settingBannerId, '_blank');
            this.isLoading = false;
          },
        
        onSearch() {
            this.isLoading = true;
            this.filter = "";
            //let fromDate = this.$refs.datepickerfromdate.fromDate;
            //let toDate =  this.$refs.datepickertodate.toDate;
            //let fromDate2 = this.$refs.datepickerfromdate2.fromDate2;
            //let toDate2 =  this.$refs.datepickertodate2.toDate2;
            
            let beginFrom = this.$refs.datepicker1.fromDate;
            let beginTo   = this.$refs.datepicker1.toDate;

            let endFrom   = this.$refs.datepicker2.fromDate;
            let endTo     = this.$refs.datepicker2.toDate;


            this.language = this.$refs.language.value;
            this.status = this.$refs.status.value;

            if (beginFrom && beginTo) {
                this.filter += `[DateBegin]>='${beginFrom} 00:00:00.000'
                                AND [DateBegin]<='${beginTo} 23:59:59.000'`;
            }

            if (endFrom && endTo) {
                this.filter += (this.filter ? ' AND ' : '') +
                                `[DateEnd]>='${endFrom} 00:00:00.000'
                                AND [DateEnd]<='${endTo} 23:59:59.000'`;
            }

            // if(this.$refs.datepickerfromdate.fromDate != null && this.$refs.datepickertodate.toDate != null){
            //     this.filter = `[DateBegin]>='${fromDate} 00:00:00.000' AND [DateBegin]<='${toDate} 23:59:59.000'`;
            // }
            // if(this.$refs.datepickerfromdate2.fromDate2 != null && this.$refs.datepickerfromdate2.toDate2 != null){
            //     this.filter = `[DateEnd]>='${fromDate2} 00:00:00.000' AND [DateEnd]<='${toDate2} 23:59:59.000'`;
            // }
            if(this.language) {
                this.filter +=  ` AND [Language]='${this.language}'`;
            }
            if(this.status) {
                this.filter +=  ` AND [Status]='${this.status}'`;
            }
           

            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;

            this.language = '';
            this.status = '';
            this.fromDate = '';
            this.toDate = '';
            this.fromDate2 = '';
            this.toDate2 = '';

            this.$refs.language.value = '';
            this.$refs.status.value = '';
            // this.$refs.datepickerfromdate.resetDate();
            // this.$refs.datepickertodate.resetDate2();
            // this.$refs.datepickerfromdate2.resetDate();
            // this.$refs.datepickertodate2.resetDate2();
            this.$refs.datepicker1.reset();
            this.$refs.datepicker2.reset();


            this.filter = '';
            this.isLoading = false;
            this.$refs.datatable.refresh();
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
    }
});