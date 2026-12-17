import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import DatePickerFromDate from '../../VueComponents/DatePickerFromDate.vue';
import DatePickerToDate from '../../VueComponents/DatePickerToDate.vue';
import DatePickerFromDate2 from '../../VueComponents/DatePickerFromDate2.vue';
import DatePickerToDate2 from '../../VueComponents/DatePickerToDate2.vue';
//import Currencytable from '../../VueComponents/Currencytable';
//import Dialog2 from '../../VueComponents/Dialog2';
import moment from 'moment'; 
import * as XLSX from 'xlsx';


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
        //console.log(this.columnName);
        console.log('mounted'); 
        $('.dropdown-toggle').dropdown();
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
        'date-picker-from-date2': DatePickerFromDate2,
        'date-picker-to-date2': DatePickerToDate2,
        //'currencytable': Currencytable,
        //'dialog2': Dialog2,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        walletId:"",
        memberId:"",
        merchantId: 0,
        loginUserName:"",
        fullName:"",
        accTypeDescr:"",
        accModeDescr:"",
        status:"",
        redirect_status: "",
        redirect_fromDate: "",
        redirect_toDate: "",
        dateLastLogin:"",
        dateRegister:"",
        //decimalplace: DECIMAL_PLACE,
        referralCode:"",
        memberRank:"",
        directUpline:"",
        recentActiveIP:"",
        registerIP:"",
        memberlist: {},
        memberwallet: [],
        adjustmentValues: {},
        firstIn: true,
        m:"",
        l:"",
        member: {},
        // VueServerTable Property Start Here
        vwName: '[vwBOffice_TransRequestDeposit]',
        sortColumn: 'DateCreate DESC',
        filter: '',
        fromDate: '',
        toDate: '',
        isLoading: false,
        isStartSearch: false,
        totalOrderAmount: 0,
        totalOrderAmountSuccess: 0,
        columnName: 'TRequestId,TransId,LoginUsername,Amount,Rate,UploadUrl,DateCreate,Remark_Verify,MemberId_Verify,Date_Verify,Status,MemberId,UserDisplayName,BankId,BankAccHolder,BankAccNo,BankName,CurrencyId,CurrencyName,CurrencyDescr,ConvertRateAmount,CurrencyConvert,VerifyBy,Remark,StatusDescr',
        options: {
            headings: headings,
            sortable: ['DateCreate DESC'],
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

            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;
            this.loginUsername = this.$refs.loginUsername.value;
            this.currencyName = this.$refs.currencyName.value;
            this.status = this.$refs.status.value;
           
            if(this.$refs.datepickerfromdate.fromDate != null && this.$refs.datepickertodate.toDate != null){
                this.filter += ` AND [DateCreate]>='${fromDate} 00:00:00.000' AND [DateCreate]<='${toDate} 23:59:59.000'`;
            }
            if (this.loginUsername) {
                this.filter += ` AND [LoginUsername] LIKE '%${this.loginUsername}%'`;
            }
            if(this.currencyName) {
                this.filter += ` AND [CurrencyId] LIKE '%${this.currencyName}%'`;
            }
            if (this.status) {
                this.filter += ` AND [Status] LIKE '%${this.status}%'`;
            }
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            
            this.loginUsername = '';
            this.currencyName = '';
            this.status = '';
            // this.orderNo = '';
            // this.status = '';

            this.$refs.loginUsername.value = '';
            this.$refs.currencyName.value = '';
            this.$refs.status.value = '';
            this.fromDate = '';
            this.toDate = '';
            this.$refs.datepickerfromdate.resetDate();
            this.$refs.datepickertodate.resetDate2();

            this.filter = '';
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        dateChange(value) {
            const DATE_FORMAT = 'YYYY-MM-DD 00:00:00.000';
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

        redirectToEditPage(TransId){
            this.isLoading = true;
            //window.location.href = `${this.BASE_URL}/WalletAdminVerification/EditDeposit/${TransId}`;
            window.open(this.BASE_URL + '/WalletAdminVerification/EditDeposit/' + TransId, '_blank');
            //window.open(`${this.BASE_URL}/WalletAdminVerification/EditDeposit/${orderid}`);
            this.isLoading = false;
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

        exportToExcel() {
            // Make axios request to get full data
            const excludeColumns = ['UploadUrl','MemberId_Verify','Status','MemberId','BankId','CurrencyId','CurrencyName'];
            //TRequestId,TransId,LoginUsername,Amount,Rate,UploadUrl,DateCreate,Remark_Verify,MemberId_Verify,Date_Verify,
            // Status,MemberId,UserDisplayName,BankId,BankAccHolder,BankAccNo,BankName,CurrencyId,CurrencyName,CurrencyDescr,
            // ConvertRateAmount,CurrencyConvert,VerifyBy,Remark,StatusDescr
            const columns = this.columnName.split(',').filter(col => !excludeColumns.includes(col));

            const amountColumns = ['Amount', 'Rate', 'ConvertRateAmount'];
            const params = {
                table_name: '[vwBOffice_TransRequestDeposit]',
                column_name: this.columnName,
                ParamObject: this.paramObject,
                custom_filter: '',
                sort_column: this.sortColumn,
                page: "1",
                limit: "1000",
                orderBy: this.sortColumn,
                ascending: 0,
                customQueries: this.customQueries,
            };
            this.isLoading = true;
            axios.get(`${baseUrl}/API/SearchList/`,{
                params: params
            })
            .then(response => {
                if (response.data.data.length != 4) {
                    const JsonData = JSON.parse(response.data.data);
                    //console.log(JsonData);
                    
                    // Export data to excel
                    const exportData = JsonData.map(row => {
                        const mappedRow = {};
                        columns.forEach(col => {
                            if (amountColumns.includes(col)) {
                            mappedRow[col] = Math.abs(parseFloat(row[col]) || 0);
                            } else {
                            mappedRow[col] = row[col] ?? '';
                            }
                        });
                        return mappedRow;
                    });

                    const worksheet = XLSX.utils.json_to_sheet(exportData);
                    const workbook = XLSX.utils.book_new();
                    XLSX.utils.book_append_sheet(workbook, worksheet, 'Sheet1');
                    XLSX.writeFile(workbook, 'ApproveDepositRequest.xlsx');
                    this.isLoading = false;
                }
            })
            .catch(error => {
                this.isLoading = false;
                console.log(error)
            })
        }
        
    }
});