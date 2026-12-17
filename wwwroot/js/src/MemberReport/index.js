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
        this.comColumns();
    },

    mounted() {
        const today = new Date();
        const fromDate = new Date(today);
        fromDate.setDate(fromDate.getDate() - 30);
        this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
        this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);

        this.fromDate = moment().subtract(30, 'days').format('YYYY-MM-DD');
        this.toDate = moment().format('YYYY-MM-DD');
        this.fetchGrandTotal();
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
        userId: CurrentUserId,
        // VueServerTable Property Start Here
        vwName: 'spBO_ReportMemberSummary',
        sortColumn: 'DateLastLogin',
        fromDate: '',
        toDate: '',
        gameVendors:'',
        gameCategories:'',
        usernames:'',
        timePeriod:'',
        dateFilter:'',
        filter: '',
        status: '',
        filterType: '',
        compareOperator: '',
        compareValue: '',
        sumTotalWalletIn_Cnt: 0,
        sumTotalWalletIn_Amt: 0,
        sumTotalWalletOut_Cnt: 0,
        sumTotalWalletOut_Amt: 0,
        sumTotalBonus_Cnt: 0,
        sumTotalBonus_Amt: 0,
        sumTotalCommRebate_Cnt: 0,
        sumTotalCommRebate_Amt: 0,
        sumTotalTurnover_Amt: 0,
        sumTotalBetReal_Cnt: 0,
        sumTotalBetReal_Amt: 0,
        sumTotalBetFree_Cnt: 0,
        sumTotalBetFree_Amt: 0,
        sumTotalBetPayout_Cnt: 0,
        sumTotalBetPayout_Amt: 0,
        sumTotalBetAdjust_Cnt: 0,
        sumTotalBetAdjust_Amt: 0,
        sumTotalGrossBalance: 0,
        sumTotalWinLoss: 0,
        grandTotal: {
            WalletIn_Cnt: 0,
            WalletIn_Amt: 0,
            WalletOut_Cnt: 0,
            WalletOut_Amt: 0,
            WalletBal: 0,
            Bonus_Cnt: 0,
            Bonus_Amt: 0,
            CommRebate_Cnt: 0,
            CommRebate_Amt: 0,
            Turnover_Amt: 0,
            BetReal_Cnt: 0,
            BetReal_Amt: 0,
            BetFree_Cnt: 0,
            BetFree_Amt: 0,
            BetPayout_Cnt: 0,
            BetPayout_Amt: 0,
            BetAdjust_Cnt: 0,
            BetAdjust_Amt: 0,
            WinLoss: 0
        },
        columnName: 'MemberId,LoginUsername,DateLastLogin,Status,WalletIn_Cnt,WalletIn_Amt,WalletOut_Cnt,WalletOut_Amt,WalletBal,Bonus_Cnt,Bonus_Amt,CommRebate_Cnt,CommRebate_Amt,Turnover_Amt,BetReal_Cnt,BetReal_Amt,BetFree_Cnt,BetFree_Amt,BetPayout_Cnt,BetPayout_Amt,BetAdjust_Cnt,BetAdjust_Amt,WinLoss,DateRegister,StatusDescr',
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
                let fromDate = moment().subtract(30, 'days').format('YYYY-MM-DD');
                let toDate = moment().format('YYYY-MM-DD');
                const params = {
                    table_name: this.$parent.vwName,
                    column_name: this.$parent.columnName,
                    custom_filter: (this.$parent.filter === '' 
                        ? (this.$parent.dateFilter ? `'${this.$parent.dateFilter}'` : `'A'`) + `,` +
                          `'${fromDate} 00:00:00.000','${toDate} 23:59:59.000',` +
                          (this.$parent.timePeriod ? `'${this.$parent.timePeriod}'` : `'A'`) + `,` +
                          (this.$parent.gameVendors ? `'${this.$parent.gameVendors}'` : `''`) + `,` +
                          (this.$parent.gameCategories ? `'${this.$parent.gameCategories}'` : `''`) + `,` +
                          (this.$parent.usernames ? `'${this.$parent.usernames}'` : `''`) + `,` +
                          (this.$parent.status ? `'${this.$parent.status}'` : `'-'`) + `,` +
                          (this.$parent.filterType ? `'${this.$parent.filterType}'` : `'-'`) + `,` +
                          (this.$parent.compareOperator ? `'${this.$parent.compareOperator}'` : `'-'`) + `,` +
                          (this.$parent.compareValue ? `'${this.$parent.compareValue}'` : `''`) + `,` +
                          this.$parent.userId
                        : this.$parent.filter),
                    sort_column: this.$parent.sortColumn,
                    page: this.page,
                    limit: this.limit,
                    orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
                    ascending: this.orderBy['descending'] ? 1 : 0,
                    customQueries: this.customQueries,
                };
                return this.axios.get(`${baseUrl}/API/SearchList_SP`, {
                    params: params,
                }).catch(function (e) {
                    this.$parent.isLoading = false;
                    this.dispatch('error', e);
                }.bind(this));
            },
            responseAdapter: function(resp) {
                
                this.$parent.isLoading = false;
                const data = JSON.parse(resp.data.data);
                if (!isObjectEmpty(data) && resp.data.data.length > 4)
                {
                    this.$parent.sumTotalWalletIn_Cnt = this.$parent.sumTotalWalletIn_Amt = this.$parent.sumTotalWalletOut_Cnt = this.$parent.sumTotalWalletOut_Amt = this.$parent.sumTotalBonus_Cnt = this.$parent.sumTotalBonus_Amt = this.$parent.sumTotalCommRebate_Cnt =  0;
                    this.$parent.sumTotalCommRebate_Amt = this.$parent.sumTotalTurnover_Amt = this.$parent.sumTotalBetReal_Cnt = this.$parent.sumTotalBetReal_Amt = this.$parent.sumTotalBetFree_Cnt = this.$parent.sumTotalBetFree_Amt =  0;
                    this.$parent.sumTotalBetPayout_Cnt = this.$parent.sumTotalBetPayout_Amt = this.$parent.sumTotalBetAdjust_Cnt = this.$parent.sumTotalBetAdjust_Amt = this.$parent.sumTotalGrossBalance = this.$parent.sumTotalWinLoss = 0;
                    for (let i=0; i<data.length; i++)
                    {
                        this.$parent.sumTotalWalletIn_Cnt += parseFloat(data[i].WalletIn_Cnt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalWalletIn_Amt += parseFloat(data[i].WalletIn_Amt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalWalletOut_Cnt += parseFloat(data[i].WalletOut_Cnt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalWalletOut_Amt += parseFloat(data[i].WalletOut_Amt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalBonus_Cnt += parseFloat(data[i].Bonus_Cnt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalBonus_Amt += parseFloat(data[i].Bonus_Amt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalCommRebate_Cnt += parseFloat(data[i].CommRebate_Cnt.replace(/[^\d\.\-]/g, ""));                        
                        this.$parent.sumTotalCommRebate_Amt += parseFloat(data[i].CommRebate_Amt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalTurnover_Amt += parseFloat(data[i].Turnover_Amt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalBetReal_Cnt += parseFloat(data[i].BetReal_Cnt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalBetReal_Amt += parseFloat(data[i].BetReal_Amt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalBetFree_Cnt += parseFloat(data[i].BetFree_Cnt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalBetFree_Amt += parseFloat(data[i].BetFree_Amt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalBetPayout_Cnt += parseFloat(data[i].BetPayout_Cnt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalBetPayout_Amt += parseFloat(data[i].BetPayout_Amt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalBetAdjust_Cnt += parseFloat(data[i].BetAdjust_Cnt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalBetAdjust_Amt += parseFloat(data[i].BetAdjust_Amt.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalGrossBalance += parseFloat(data[i].WalletBal.replace(/[^\d\.\-]/g, ""));
                        this.$parent.sumTotalWinLoss += parseFloat(data[i].WinLoss.replace(/[^\d\.\-]/g, ""));
                    }
                }
                else {
                    this.$parent.sumTotalWalletIn_Cnt = 0;
                    this.$parent.sumTotalWalletIn_Amt = 0;
                    this.$parent.sumTotalWalletOut_Cnt = 0;
                    this.$parent.sumTotalWalletOut_Amt = 0;
                    this.$parent.sumTotalBonus_Cnt = 0;
                    this.$parent.sumTotalBonus_Amt = 0;
                    this.$parent.sumTotalCommRebate_Cnt = 0; 
                    this.$parent.sumTotalCommRebate_Amt = 0;
                    this.$parent.sumTotalTurnover_Amt = 0;
                    this.$parent.sumTotalBetReal_Cnt = 0;
                    this.$parent.sumTotalBetReal_Amt = 0;
                    this.$parent.sumTotalBetFree_Cnt = 0;
                    this.$parent.sumTotalBetFree_Amt = 0;
                    this.$parent.sumTotalBetPayout_Cnt = 0;
                    this.$parent.sumTotalBetPayout_Amt = 0;
                    this.$parent.sumTotalBetAdjust_Cnt = 0;
                    this.$parent.sumTotalBetAdjust_Amt = 0;
                    this.$parent.sumTotalGrossBalance = 0;
                    this.$parent.sumTotalWinLoss = 0;
                }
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
                //console.log(response.data);
            })
            .catch(error => {
                this.isLoading = false;
                console.log(error)
            })
        },
        onSearch() {
            this.isLoading = true;
            this.filter = "";
            //let selectedUsernames = Array.from(this.$refs.usernames.selectedOptions).map(option => option.value);
            let selectedgameVendors = Array.from(this.$refs.gameVendors.selectedOptions).map(option => option.value);
            let selectedgameCategories = Array.from(this.$refs.gameCategories.selectedOptions).map(option => option.value);
            this.usernames = this.$refs.Username.value; // selectedUsernames.join('|');
            this.gameVendors = selectedgameVendors.join('|');
            this.gameCategories = selectedgameCategories.join('|');
            this.timePeriod = this.$refs.timePeriod.value;
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;
            this.timePeriod = this.$refs.timePeriod.value;
            this.dateFilter = this.$refs.dateFilter.value;
            this.status = this.$refs.status.value;
            this.filterType = this.$refs.filterType.value;
            this.compareOperator = this.$refs.compareOperator.value;
            this.compareValue = this.$refs.compareValue.value;
            

            if (fromDate != null && toDate != null) {
                this.filter = `${this.dateFilter ? `'${this.dateFilter}'` : `'A'`}, ` +
                              `'${fromDate} 00:00:00.000', '${toDate} 23:59:59.000', ` +
                              `${this.timePeriod ? `'${this.timePeriod}'` : `''`}, ` +
                              `${this.gameVendors ? `'${this.gameVendors}'` : `''`}, ` +
                              `${this.gameCategories ? `'${this.gameCategories}'` : `''`}, ` +
                              `${this.usernames ? `'${this.usernames}'` : `''`}, `+
                              `${this.status ? `'${this.status}'` : `''`}, `+
                              `${this.filterType ? `'${this.filterType}'` : `''`}, ` +
                              `${this.compareOperator ? `'${this.compareOperator}'` : `''`}, ` +
                              `${this.compareValue ? `'${this.compareValue}'` : `''`}, ` +
                              `${this.userId}`;
            }

            this.isLoading = false;
            this.$refs.datatable.refresh();
            this.fetchGrandTotal();
        },

        resetFilters() {
            this.isLoading = true;
            this.timePeriod = '';
            this.usernames = '';
            this.gameVendors = '';
            this.gameCategories = '';
            this.fromDate = '';
            this.toDate = '';
            this.dateFilter = '';
            this.status = '';
            this.filterType = '';
            this.compareOperator = '';
            this.compareValue = '';

            //$(this.$refs.usernames).val(null).trigger('change');
            $(this.$refs.gameVendors).val(null).trigger('change');
            $(this.$refs.gameCategories).val(null).trigger('change');
            this.$refs.timePeriod.value = 'A';
            this.$refs.dateFilter.value = 'A';
            this.$refs.status.value = '-';
            this.$refs.filterType.value = '-';
            this.$refs.compareOperator.value = '-';
            this.$refs.compareValue.value = '';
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
        removeTotalOriGamePNL(TotalOriGamePNL) {
            return TotalOriGamePNL.replace(/\.?0+$/, '');
        },
        removeTotalOriGamePNLRatio(TotalOriGamePNLRatio) {
            return TotalOriGamePNLRatio.replace(/\.?0+$/, '');
        },  
        removeTotalOriGameBetting(TotalOriGameBetting) {
            return TotalOriGameBetting.replace(/\.?0+$/, '');
        },  
        removeTotalOriGameWinning(TotalOriGameWinning) {
            return TotalOriGameWinning.replace(/\.?0+$/, '');
        },    
        removeTotalSportGamePNL(TotalSportGamePNL) {
            return TotalSportGamePNL.replace(/\.?0+$/, '');
        },
        removeTotalSportGamePNLRatio(TotalSportGamePNLRatio) {
            return TotalSportGamePNLRatio.replace(/\.?0+$/, '');
        },  
        removeTotalSportGameBetting(TotalSportGameBetting) {
            return TotalSportGameBetting.replace(/\.?0+$/, '');
        },  
        removeTotalSportGameWinning(TotalSportGameWinning) {
            return TotalSportGameWinning.replace(/\.?0+$/, '');
        },   
        removeTotalSlotGamePNL(TotalSlotGamePNL) {
            return TotalSlotGamePNL.replace(/\.?0+$/, '');
        },
        removeTotalSlotGamePNLRatio(TotalSlotGamePNLRatio) {
            return TotalSlotGamePNLRatio.replace(/\.?0+$/, '');
        },  
        removeTotalSlotGameBetting(TotalSlotGameBetting) {
            return TotalSlotGameBetting.replace(/\.?0+$/, '');
        },  
        removeTotalSlotGameWinning(TotalSlotGameWinning) {
            return TotalSlotGameWinning.replace(/\.?0+$/, '');
        },   
        removeTotalLiveGamePNL(TotalLiveGamePNL) {
            return TotalLiveGamePNL.replace(/\.?0+$/, '');
        },
        removeTotalLiveGamePNLRatio(TotalLiveGamePNLRatio) {
            return TotalLiveGamePNLRatio.replace(/\.?0+$/, '');
        },  
        removeTotalLiveGameBetting(TotalLiveGameBetting) {
            return TotalLiveGameBetting.replace(/\.?0+$/, '');
        },  
        removeTotalLiveGameWinning(TotalLiveGameWinning) {
            return TotalLiveGameWinning.replace(/\.?0+$/, '');
        }, 
        removeTotalBonusAmt(TotalBonusAmt) {
            return TotalBonusAmt.replace(/\.?0+$/, '');
        }, 
        removeTotalRebateAmt(TotalRebateAmt) {
            return TotalRebateAmt.replace(/\.?0+$/, '');
        }, 
        removeTotalDeposit(TotalDeposit) {
            return TotalDeposit.replace(/\.?0+$/, '');
        }, 
        removeTotalWithdraw(TotalWithdraw) {
            return TotalWithdraw.replace(/\.?0+$/, '');
        }, 
        removeTotalWithdrawFee(TotalWithdrawFee) {
            return TotalWithdrawFee.replace(/\.?0+$/, '');
        },   
        removeTotalManualTransferIn(TotalManualTransferIn) {
            return TotalManualTransferIn.replace(/\.?0+$/, '');
        }, 
        removeTotalManualTransferOut(TotalManualTransferOut) {
            return TotalManualTransferOut.replace(/\.?0+$/, '');
        }, 
        getTotalOriGamePNL(TotalOriGamePNL) {
            if (TotalOriGamePNL > 0) {
                return 'black';
            } 
            else if(TotalOriGamePNL < 0) {
                return 'red';
            }
            else{
                return 'black';
            }
        },
        getTotalOriGamePNLRatio(TotalOriGamePNLRatio) {
            if (TotalOriGamePNLRatio > 0) {
                return 'black';
            } 
            else if(TotalOriGamePNLRatio < 0) {
                return 'red';
            }
            else{
                return 'black';
            } 
        },
        getTotalSportGamePNL(TotalSportGamePNL) {
            if (TotalSportGamePNL > 0) {
                return 'black';
            } 
            else if(TotalSportGamePNL < 0) {
                return 'red';
            }
            else{
                return 'black';
            }
        },
        getTotalSportGamePNLRatio(TotalSportGamePNLRatio) {
            if (TotalSportGamePNLRatio > 0) {
                return 'black';
            } 
            else if(TotalSportGamePNLRatio < 0) {
                return 'red';
            }
            else{
                return 'black';
            }
        },
        getTotalSlotGamePNL(TotalSlotGamePNL) {
            if (TotalSlotGamePNL > 0) {
                return 'black';
            } 
            else if(TotalSlotGamePNL < 0) {
                return 'red';
            }
            else{
                return 'black';
            }
        },
        getTotalSlotGamePNLRatio(TotalSlotGamePNLRatio) {
            if (TotalSlotGamePNLRatio > 0) {
                return 'black';
            } 
            else if(TotalSlotGamePNLRatio < 0) {
                return 'red';
            }
            else{
                return 'black';
            }
        },
        getTotalLiveGamePNL(TotalLiveGamePNL) {
            if (TotalLiveGamePNL > 0) {
                return 'black';
            } 
            else if(TotalLiveGamePNL < 0) {
                return 'red';
            }
            else{
                return 'black';
            }
        },
        getTotalLiveGamePNLRatio(TotalLiveGamePNLRatio) {
            if (TotalLiveGamePNLRatio > 0) {
                return 'black';
            } 
            else if(TotalLiveGamePNLRatio < 0) {
                return 'red';
            }
            else{
                return 'black';
            }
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
       
        moneyFormat2(price, sign = '') {
            if (price == null) return { value: sign + "0.00", class: '' };
        
            const numericValue = parseFloat(price);
            const colorClass = numericValue < 0 ? 'text-red' : '';
            const truncatedValue = Math.trunc(Math.abs(numericValue) * 100) / 100;
            const [integerPart, decimalPart = ''] = truncatedValue.toFixed(2).split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            let returnValue = `${formattedInteger}.${decimalPart}`;
            if (numericValue < 0) {
                returnValue = '-' + returnValue;
            }
        
            return {
                value: sign + returnValue,
                class: colorClass
            };
        },

        formatDate(dateStr) {
            if (!dateStr) return "-"; // null or undefined
            // Check default SQL date
            return dateStr.startsWith("1900-01-01") ? "-" : dateStr;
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
        
        fetchGrandTotal() {
            this.isLoading = true;

            let fromDate = this.fromDate || moment().subtract(30, 'days').format('YYYY-MM-DD');
            let toDate = this.toDate || moment().format('YYYY-MM-DD');

            const params = {
                table_name: 'spBO_ReportMemberSummary_GrantTotal',
                column_name: this.columnName,
                custom_filter: (this.filter === '' || !this.filter
                                ? (this.dateFilter ? `'${this.dateFilter}'` : `'A'`) + `,` +
                                `'${fromDate} 00:00:00.000','${toDate} 23:59:59.000',` +
                                (this.timePeriod ? `'${this.timePeriod}'` : `'A'`) + `,` +
                                (this.gameVendors ? `'${this.gameVendors}'` : `''`) + `,` +
                                (this.gameCategories ? `'${this.gameCategories}'` : `''`) + `,` +
                                (this.usernames ? `'${this.usernames}'` : `''`) + `, ` +
                                (this.status ? `'${this.status}'` : `'-'`) + `,` +
                                (this.filterType ? `'${this.filterType}'` : `'-'`) + `,` +
                                (this.compareOperator ? `'${this.compareOperator}'` : `'-'`) + `,` +
                                (this.compareValue ? `'${this.compareValue}'` : `''`) + `,` +
                                this.userId
                                : this.filter),
                sort_column: this.sortColumn,
                page: 1,
                limit: 1000,
                orderBy: this.sortColumn,
                ascending: 1,
                customQueries: [],
            };

            this.axios.get(`${this.BASE_URL}/API/SearchList_SP`, { params })
                .then(response => {
                    this.isLoading = false;
                    const data = JSON.parse(response.data.data);
                    const gt = data[0] || {};
                    console.log(data);
                    this.grandTotal = {
                        WalletIn_Cnt: Number(gt.WalletIn_Cnt || 0),
                        WalletIn_Amt: Number(gt.WalletIn_Amt || 0),
                        WalletOut_Cnt: Number(gt.WalletOut_Cnt || 0),
                        WalletOut_Amt: Number(gt.WalletOut_Amt || 0),
                        WalletBal: Number(gt.WalletBal || 0),
                        Bonus_Cnt: Number(gt.Bonus_Cnt || 0),
                        Bonus_Amt: Number(gt.Bonus_Amt || 0),
                        CommRebate_Cnt: Number(gt.CommRebate_Cnt || 0),
                        CommRebate_Amt: Number(gt.CommRebate_Amt || 0),
                        Turnover_Amt: Number(gt.Turnover_Amt || 0),
                        BetReal_Cnt: Number(gt.BetReal_Cnt || 0),
                        BetReal_Amt: Number(gt.BetReal_Amt || 0),
                        BetFree_Cnt: Number(gt.BetFree_Cnt || 0),
                        BetFree_Amt: Number(gt.BetFree_Amt || 0),
                        BetPayout_Cnt: Number(gt.BetPayout_Cnt || 0),
                        BetPayout_Amt: Number(gt.BetPayout_Amt || 0),
                        BetAdjust_Cnt: Number(gt.BetAdjust_Cnt || 0),
                        BetAdjust_Amt: Number(gt.BetAdjust_Amt || 0),
                        WinLoss: parseFloat(String(gt.WinLoss).replace(/,/g, '') || 0)
                    };
                    console.log(this.grandTotal);

                })
                .catch(err => {
                    this.isLoading = false;
                    console.error('Error fetching grand total:', err);
                });
        }

    }
});