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
        console.log('created');
        this.comColumns();
    },

    mounted() {
        console.log('mounted');
        const today = new Date();
        const fromDate = new Date(today);
        fromDate.setDate(fromDate.getDate() - 30);
        this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
        this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);
    },

    components: {
        'clip-loader': ClipLoader,
        'date-picker-from-date': DatePickerFromDate,
        'date-picker-to-date': DatePickerToDate,
        'currencytable': Currencytable,
        'dialog2': Dialog2,
    },

    data: {
        selectedGameType: 'Ori',
        columnsObject: {
            Ori: 'MemberId,Username,TotalOriGamePNL,TotalOriGamePNLRatio,TotalOriGameBetting,TotalOriGameWinning',
            Sport: 'MemberId,Username,TotalSportGamePNL,TotalSportGamePNLRatio,TotalSportGameBetting,TotalSportGameWinning',
            Slot: 'MemberId,Username,TotalSlotGamePNL,TotalSlotGamePNLRatio,TotalSlotGameBetting,TotalSlotGameWinning',
            Live: 'MemberId,Username,TotalLiveGamePNL,TotalLiveGamePNLRatio,TotalLiveGameBetting,TotalLiveGameWinning',
        },
        BASE_URL: baseUrl,
        isLoading: false,
        memberlist: {},
        memberId:"",
        // VueServerTable Property Start Here
        vwName: 'spBoffice_MemberTransSummary',
        sortColumn: 'MemberId',
        filter: '',
        columnName: 'MemberId,Username,TotalOriGamePNL,TotalOriGamePNLRatio,TotalOriGameBetting,TotalOriGameWinning,TotalSportGamePNL,TotalSportGamePNLRatio,TotalSportGameBetting,TotalSportGameWinning,TotalSlotGamePNL,TotalSlotGamePNLRatio,TotalSlotGameBetting,TotalSlotGameWinning,TotalLiveGamePNL,TotalLiveGamePNLRatio,TotalLiveGameBetting,TotalLiveGameWinning',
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
                    column_name: this.$parent.comColumns(true),
                    custom_filter: this.$parent.filter,
                    sort_column: this.$parent.sortColumn,
                    page: this.page,
                    limit: this.limit,
                    orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
                    ascending: this.orderBy['ascending'] ? 1 : 0,
                    customQueries: this.customQueries
                };
                return this.axios.get(`${baseUrl}/API/SearchList_StoredProcedure_MemberReport`, {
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
        comColumns(isAction = false, hiddenColumns = []) {
            const selectedColumns = this.columnsObject[this.selectedGameType];     
                if (!selectedColumns) {
                    //console.error(`Columns not found for game type: ${this.selectedGameType}`);
                    return '';
                }         
            const columnNameArr = Array.isArray(selectedColumns) ? selectedColumns : selectedColumns.split(',');
            hiddenColumns.forEach(column => {
            const columnIndex = columnNameArr.indexOf(column);
                if (columnIndex !== -1) {
                    columnNameArr.splice(columnIndex, 1);
                }
            });
            const result = columnNameArr.join(',');
            //console.log('Selected Columns:', result);
            return result;
          },
        updateColumns() {
        //console.log('Selected Game Type:', this.selectedGameType);
        this.$refs.datatable.refresh(); 
        },
        convertToColumnsArray(columns) {
            return Array.isArray(columns) ? columns : columns.split(',');
        },
        handleSelectChange(selectedValue) {
            if (this.$refs.datatable) {
                this.$refs.datatable.setLimit(parseInt(selectedValue));
            }
            //console.log('Selected value:', selectedValue);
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
            this.username = this.$refs.username.value;
            this.downline = this.$refs.downline.value;
            let fromDate = this.$refs.datepickerfromdate.fromDate;
            let toDate =  this.$refs.datepickertodate.toDate;

            if(this.$refs.datepickerfromdate.fromDate != null && this.$refs.datepickertodate.toDate != null){
                this.filter = `[fromDate]>='${fromDate} 00:00:00.000' AND [toDate]<='${toDate} 23:59:59.000'`;
            }
            if(this.username) {
                this.filter += ` AND [Username] LIKE '%${this.username}%'`;
            }
            if(this.downline) {
                this.filter += ` AND [Downline] LIKE '%${this.downline}%'`;
            }
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
        resetFilters() {
            this.isLoading = true;
            this.username = '';
            this.downline = '';
            this.fromDate = '';
            this.toDate = '';

            this.$refs.username.value = '';
            this.$refs.downline.value = '';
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
    }
});