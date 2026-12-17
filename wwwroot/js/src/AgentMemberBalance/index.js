import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import PopUpCurrency from '../../VueComponents/PopUpCurrency.vue';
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
        'pop-up-currency': PopUpCurrency,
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
        agentId:memberIdFromController,
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_MemberBalance',
        sortColumn: 'MemberId',
        filter: '',
        columnName: 'MemberId,LoginUsername,UnfinishedFlow,TotalFreeze,TotalAvailable,TotalAsset,CurrencyName',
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
                const params = {
                    table_name: this.$parent.vwName,
                    column_name: this.$parent.columnName,
                    custom_filter: this.$parent.filter,
                    sort_column: this.$parent.sortColumn,
                    page: this.page,
                    limit: this.limit,
                    orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
                    ascending: this.orderBy['ascending'] ? 1 : 0,
                    customQueries: this.customQueries,
                    newagentId: this.$parent.agentId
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
        return: {
          memberlist: {
            memberbalanceModel: [
                {
                    usd: '',
                    brl: '',
                    myr: '',
                    usdt: '',
                    trx: '',
                },
            ],
          },
          isLoading: false, 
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
        //         //console.log(this.memberlist);
        //     })
        //     .catch(error => {
        //         this.isLoading = false;
        //         console.log(error)
        //     })
        // },
        onSearch() {
            this.isLoading = true;
            this.filter = "";
            this.loginUserName = this.$refs.loginUserName.value;

            if(this.loginUserName) {
                if (this.loginUserName.includes('%')) 
                {
                    this.filter += ` AND [LoginUserName] LIKE '${this.loginUserName}'`;
                } 
                else {
                    this.filter += ` AND [LoginUserName] = '${this.loginUserName}'`;
                }
            }
            // if(this.loginUserName) {
            //     this.filter += ` AND [LoginUsername] LIKE '%${this.loginUserName}%'`;
            // }

            this.isLoading = false;
            this.$refs.datatable.refresh();   
        },
        resetFilters() {
            this.isLoading = true;
            this.loginUserName = '';

            this.$refs.loginUserName.value = '';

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
        // removeUnfinishedFlow(UnfinishedFlow) {
        //     return UnfinishedFlow.replace(/\.?0+$/, '');
        // },    
        // removeTotalFreeze(TotalFreeze) {
        //     return TotalFreeze.replace(/\.?0+$/, '');
        // },
        // removeTotalAvailable(TotalAvailable) {
        //     return TotalAvailable.replace(/\.?0+$/, '');
        // },
        // removeTotalAsset(TotalAsset) {
        //     return TotalAsset.replace(/\.?0+$/, '');
        // }, 
        // removeUnfinishedFlow(UnfinishedFlow) {
        //     // Ensure input is a string to safely manipulate
        //     const numericValue = parseFloat(UnfinishedFlow);
            
        //     // Truncate to two decimal places without rounding
        //     const truncatedValue = Math.trunc(numericValue * 100) / 100;
        
        //     // Convert back to a string with exactly two decimal places
        //     return truncatedValue.toFixed(2);
        // },
        removeUnfinishedFlow(UnfinishedFlow) {
            // Ensure input is a valid number
            const numericValue = parseFloat(UnfinishedFlow);
        
            if (isNaN(numericValue)) {
                return 'Invalid input'; // Handle invalid input
            }
        
            // Truncate to two decimal places without rounding
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
        
            // Convert the number to a string with two decimal places
            const parts = truncatedValue.toFixed(2).split('.');
        
            // Format the integer part with commas
            const integerPart = parts[0];
            const decimalPart = parts[1];
            const formattedIntegerPart = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
        
            // Return the formatted result
            return `${formattedIntegerPart}.${decimalPart}`;
        },
        removeTotalFreeze(TotalFreeze) {
            // Ensure input is a valid number
            const numericValue = parseFloat(TotalFreeze);
        
            if (isNaN(numericValue)) {
                return 'Invalid input'; // Handle invalid input
            }
        
            // Truncate to two decimal places without rounding
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
        
            // Convert the number to a string with two decimal places
            const parts = truncatedValue.toFixed(2).split('.');
        
            // Format the integer part with commas
            const integerPart = parts[0];
            const decimalPart = parts[1];
            const formattedIntegerPart = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
        
            // Return the formatted result
            return `${formattedIntegerPart}.${decimalPart}`;
        },
        // removeTotalFreeze(TotalFreeze) {
        //     // Ensure input is a string to safely manipulate
        //     const numericValue = parseFloat(TotalFreeze);
        
        //     // Truncate to two decimal places without rounding
        //     const truncatedValue = Math.trunc(numericValue * 100) / 100;
        
        //     // Convert back to a string with exactly two decimal places
        //     return truncatedValue.toFixed(2);
        // },
        // removeTotalAvailable(TotalAvailable) {
        //     // Ensure input is a string to safely manipulate
        //     const numericValue = parseFloat(TotalAvailable);
        
        //     // Truncate to two decimal places without rounding
        //     const truncatedValue = Math.trunc(numericValue * 100) / 100;
        
        //     // Convert back to a string with exactly two decimal places
        //     return truncatedValue.toFixed(2);
        // },
        removeTotalAvailable(TotalAvailable) {
            // Ensure input is a valid number
            const numericValue = parseFloat(TotalAvailable);
        
            if (isNaN(numericValue)) {
                return 'Invalid input'; // Handle invalid input
            }
        
            // Truncate to two decimal places without rounding
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
        
            // Convert the number to a string with two decimal places
            const parts = truncatedValue.toFixed(2).split('.');
        
            // Format the integer part with commas
            const integerPart = parts[0];
            const decimalPart = parts[1];
            const formattedIntegerPart = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
        
            // Return the formatted result
            return `${formattedIntegerPart}.${decimalPart}`;
        },
        removeTotalAsset(TotalAsset) {
            // Ensure input is a valid number
            const numericValue = parseFloat(TotalAsset);
        
            if (isNaN(numericValue)) {
                return 'Invalid input'; // Handle invalid input
            }
        
            // Truncate to two decimal places without rounding
            const truncatedValue = Math.trunc(numericValue * 100) / 100;
        
            // Convert the number to a string with two decimal places
            const parts = truncatedValue.toFixed(2).split('.');
        
            // Format the integer part with commas
            const integerPart = parts[0];
            const decimalPart = parts[1];
            const formattedIntegerPart = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
        
            // Return the formatted result
            return `${formattedIntegerPart}.${decimalPart}`;
        },

        maskFirstHalf(text, maskChar = '*') {
            if (!text) return '';

            const len = text.length;
            let keep = 0;

            if (len >= 6) {
                keep = 4;
            } else if (len > 2) {
                keep = 2;
            } else if (len === 2) {
                keep = 1;
            } else {
                keep = 0;
            }

            return maskChar.repeat(6) + text.slice(-keep);
        },
        // removeTotalAsset(TotalAsset) {
        //     // Ensure input is a string to safely manipulate
        //     const numericValue = parseFloat(TotalAsset);
        
        //     // Truncate to two decimal places without rounding
        //     const truncatedValue = Math.trunc(numericValue * 100) / 100;
        
        //     // Convert back to a string with exactly two decimal places
        //     return truncatedValue.toFixed(2);
        // }
    }
});