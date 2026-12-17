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
                const fromDateDefault = new Date(today);
                fromDateDefault.setDate(fromDateDefault.getDate() - 30);
        
                // Set default date values for your date picker
                this.$refs.datepickertodate.setDefaultDateValues(fromDateDefault, today);
        
                // Save in Vue data
                this.fromDate = moment(fromDateDefault).format('YYYY-MM-DD');
                this.toDate = moment(today).format('YYYY-MM-DD');
        
                this.$nextTick(() => {
                    const rows = this.$refs.datatable.data;
                    //this.renderProfitLossChart(rows);
                    //this.renderStakePieChart(rows);
        
                    // Use Vue data properties
                    this.fetchDownlines(this.fromDate, this.toDate);
                });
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
        expandedMemberId: null, 
        //expandedMembers: {}, 
        expandedMembers: new Set(),
        memberDetails: {}, 
        searchFromDate: null,
        searchToDate: null,
        downlines: [],
        userId: CurrentUserId,
        vwName: 'spBO_AdminProfitLossByCategory',
        sortColumn: 'Priority',
        fromDate: '',
        toDate: '',
        baseCurrency: BaseCurrency,
        BaseCurrencyName: window.BaseCurrencyName || '',
        gameVendors:'',
        gameCategories:'',
        groupType:'V',
        usernames:'',
        timePeriod:'',
        filter: '',
        sumTotalStake: 0,
        sumTotalPayout: 0,
        sumGross: 0,
        sumTotalExpenses: 0,
        sumNet: 0,
        
        columnName: 'GCategoryId,Name,TotalStake,TotalValid,TotalPayout,Gross,TotalExpenses,Net,RecStakePercent,RecStakeAmount,RecExpensesPercent,RecExpensesAmount,RecPayoutPercent,RecPayoutAmount',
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
                //console.log(this.$parent.baseCurrency);
                this.$parent.isLoading = true;
                let fromDate = moment().subtract(30, 'days').format('YYYY-MM-DD');
                let toDate = moment().format('YYYY-MM-DD');
                const params = {
                table_name: this.$parent.vwName,
                column_name: this.$parent.columnName,
                //custom_filter: this.$parent.filter,
                custom_filter:
                    (this.$parent.filter === ''
                        ? [
                            `'${toDate}'`,
                            `'${toDate}'`,
                            `'${this.$parent.baseCurrency}'`
                        ].join(',')
                        : this.$parent.filter),
                sort_column: this.$parent.sortColumn,
                page: this.page,
                limit: 9999,
                orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
                ascending: this.orderBy['ascending'] ? 1 : 0,
                customQueries: this.customQueries,
            };
                return this.axios.get(`${baseUrl}/API/SearchList_SP`, {
                    params: params,
                }).catch(function (e) {
                    this.$parent.isLoading = false;
                    this.dispatch('error', e);
                }.bind(this));
            },
            responseAdapter: function (resp) {
                this.$parent.isLoading = false;
                const data = JSON.parse(resp.data.data);

                // Reset sums
                this.$parent.sumTotalStake = 0;
                this.$parent.sumTotalPayout = 0;
                this.$parent.sumGross = 0;
                this.$parent.sumTotalExpenses = 0;
                this.$parent.sumNet = 0;

                if (Array.isArray(data)) {
                    data.forEach(row => {
                        // adj = Number(row.AdjustedPercentage);
                        //row.Percent = adj > 0 ? adj : 100;
                        row.RecStakePercent = row.RecStakePercent != null
                            ? Number(row.RecStakePercent) * 100
                            : 100;

                        row.RecExpensesPercent = row.RecExpensesPercent != null
                            ? Number(row.RecExpensesPercent) * 100
                            : 21;

                        row.RecPayoutPercent = row.RecPayoutPercent != null
                            ? Number(row.RecPayoutPercent) * 100
                            : 100;

                        const totalStake = Number(String(row.TotalStake || 0).replace(/,/g, ''));
                        const totalPayout = Number(String(row.TotalPayout || 0).replace(/,/g, ''));
                        const gross = Number(String(row.Gross || 0).replace(/,/g, ''));
                        const totalExpenses = Number(String(row.TotalExpenses || 0).replace(/,/g, ''));
                        const net = Number(String(row.Net || 0).replace(/,/g, ''));

                        this.$parent.sumTotalStake += totalStake;
                        this.$parent.sumTotalPayout += totalPayout;
                        this.$parent.sumGross += gross;
                        this.$parent.sumTotalExpenses += totalExpenses;
                        this.$parent.sumNet += net;
                    });
                }

                return {
                    data: (isObjectEmpty(data) || resp.data.data.length === 4) ? [] : data,
                    count: resp.data.count
                };
            }
            // responseAdapter: function(resp) {
            //     this.$parent.isLoading = false;
            //     const data = JSON.parse(resp.data.data);
            //     return {
            //         data: (isObjectEmpty(data) || resp.data.data.length === 4) ? [] : data,
            //         count: resp.data.count
            //     }
            // }
        },
    },

    methods: {
        comColumns(is_action = false, hiddenColumns = []) {
            let columnNameArr = this.columnName.split(',');
            if (is_action) {
                columnNameArr.push('Actions');
                columnNameArr.push('Action2');
            }
            hiddenColumns.forEach(column => {
                const columnIndex = columnNameArr.indexOf(column);
                if (columnIndex !== -1) {
                    columnNameArr.splice(columnIndex, 1);
                }
            });
            return columnNameArr;
        },
        // handleSelectChange(selectedValue) {
        //     if (this.$refs.datatable) {
        //         this.$refs.datatable.setLimit(parseInt(selectedValue));
        //     }
        //     //console.log('Selected value:', selectedValue);
        // },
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

            // Ensure refs exist
            const datePickerTo = this.$refs.datepickertodate;

            // if (!baseCurrencyInput || !datePickerTo) {
            //     console.error('Required refs are missing');
            //     this.isLoading = false;
            //     return;
            // }

            const toDate = datePickerTo.toDate;

            // Build the filter string
            this.filter = `'${toDate}','${toDate}','${this.baseCurrency}'`;

            this.isLoading = false;
            this.$refs.datatable.refresh();

            this.$nextTick(() => {
                const rows = this.$refs.datatable.data;

                //this.renderProfitLossChart(rows);
                //this.renderStakePieChart(rows);

                this.fetchDownlines(toDate, toDate);
            });

            setTimeout(() => {
                window.DisplayIncomeCalculation();
            }, 300);
        },


        resetFilters() {
            this.isLoading = true;
            //this.fromDate = '';
            this.toDate = '';

            //this.$refs.datepickerfromdate.resetDate();
            this.$refs.datepickertodate.resetDate2();

            this.filter = '';
            const today = new Date();
            const fromDate = new Date(today);
            fromDate.setDate(fromDate.getDate() - 30);
            //this.$refs.datepickerfromdate.setDefaultDateValues(fromDate, today);
            this.$refs.datepickertodate.setDefaultDateValues(fromDate, today);
            this.isLoading = false;
            this.$refs.datatable.refresh();
            
            setTimeout(() => {
                window.DisplayIncomeCalculation();
            }, 300);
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

        formatMoney(value) {
            if (value === null || value === undefined) return '0.00';

            // Remove commas and convert to number
            const numericValue = parseFloat(String(value).replace(/,/g, ''));

            // Handle invalid numbers
            if (!Number.isFinite(numericValue)) return '0';
            //if (isNaN(numericValue)) return '0.00';

            return numericValue.toLocaleString(undefined, { 
                minimumFractionDigits: 2, 
                maximumFractionDigits: 2 
            });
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
        changeCompany(price, sign = '') {
            const adjustedPrice = price * -1;
            const colorClass = adjustedPrice < 0 ? 'text-red' : '';
            const truncatedValue = Math.trunc(Math.abs(adjustedPrice) * 100) / 100;
            const pieces = truncatedValue.toString().split('');
            if (!pieces.includes('.')) {
                pieces.push('.', '0', '0');
            } else {
                const decimalIndex = pieces.indexOf('.');
                const decimalLength = pieces.length - decimalIndex - 1;
                if (decimalLength < 2) {
                    for (let i = 0; i < 2 - decimalLength; i++) {
                        pieces.push('0');
                    }
                }
            }
            let ii = pieces.indexOf('.') - 3;
            while (ii > 0) {
                pieces.splice(ii, 0, ',');
                ii -= 3;
            }
            let returnValue = pieces.join('');
            if (adjustedPrice < 0) {
                returnValue = '-' + returnValue;
            }
        
            return {
                value: sign + returnValue,
                class: colorClass
            };
        },

        onPercentChange(row) {
            // Called whenever slider moves
            //console.log('New Percent:', row.Percent);
            row.Percent = Number(row.Percent);
            // If you want, send update to backend here
        },

        calcPosition(value) {
            if (value == null || isNaN(value)) value = 100;
            const percent = ((value - 90) / 20) * 100;
            return percent + '%';
        },

        adjustedGross(row) {
            const stake = Number(row.TotalStake || 0);
            const stakePct = Number(row.RecStakePercent ?? 100);
            const payout = Number(row.TotalPayout || 0);
            const payoutPct = Number(row.RecPayoutPercent ?? 100);

            return (stake * stakePct / 100) - (payout * payoutPct / 100); // number
        },

        adjustedExpenses(row) {
            const stake = Number(row.TotalStake || 0);
            const stakePct = Number(row.RecStakePercent ?? 100);
            const expensePct = Number(row.RecExpensesPercent ?? 21);

            return (stake * stakePct / 100) * expensePct / 10000; // number
        },

        adjustedNet(row) {
            const gross = this.adjustedGross(row);
            const expenses = this.adjustedExpenses(row);

            return gross - expenses; // number
        },



        saveRow(row) {
            // Calculate adjusted payout
            const adjustedPayout = row.TotalPayout * (row.Percent || 100) / 100;

            // Get date and currency from refs
            const selectedDate = this.$refs.datepickertodate?.toDate || null;
            const currencyId = this.$refs.baseCurrency?.value || null;

            // Prepare data
            const payload = {
                GCategoryId: row.GCategoryId,
                TotalStake: row.TotalStake,
                TotalPayout: row.TotalPayout,
                TotalExpenses: row.TotalExpenses,
                Percent: row.Percent,
                AdjustedPayout: adjustedPayout,
                SelectedDate: selectedDate,   // now should work
                CurrencyId: currencyId
            };

            // Send to controller via AJAX
            //fetch('/Report/SaveAdjustedPayout', {
            fetch(`${baseUrl}/Report/SaveAdjustedPayout`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value
                },
                body: JSON.stringify(payload)
            })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    alert('Saved successfully!');
                } else {
                    alert('Error saving row: ' + data.message);
                }
            })
            .catch(err => {
                console.error(err);
                alert('An error occurred while saving.');
            });
        },

        saveAllRows() {
            const rows = this.$refs.datatable.data;
            if (!rows || rows.length === 0) {
                alert('No data to save');
                return;
            }

            const selectedDate = this.$refs.datepickertodate?.toDate || null;
            const currencyId = this.$refs.baseCurrency?.value || null;

            const payload = rows.map((row, index) => {
                // find the table row element corresponding to this row
                const tr = document.querySelectorAll('tbody tr')[index];

                // grab values directly from DOM display
                const stakeAmount = Number(tr.querySelector('.stake-amount-display')?.innerText.replace(/,/g, '') || 0);
                const payoutAmount = Number(tr.querySelector('.payout-amount-display')?.innerText.replace(/,/g, '') || 0);
                const expenseAmount = Number(tr.querySelector('.expense-amount-display')?.innerText.replace(/,/g, '') || 0);

                const percentStake = Number(tr.querySelector('.stake-percent-display')?.innerText.replace('%','') || 100);
                const percentPayout = Number(tr.querySelector('.payout-percent-display')?.innerText.replace('%','') || 100) / 100;
                const newpercentPayout = 1-percentPayout;
                const percentExpense = Number(tr.querySelector('.expense-percent-display')?.innerText.replace('%','') || 100) / 100;


                return {
                    GCategoryId: row.GCategoryId,
                    CurrencyId: currencyId,
                    SelectedDate: selectedDate,
                    PercentStake: percentStake,
                    StakeAmount: stakeAmount,       // from display
                    PercentExpense: percentExpense,
                    ExpensesAmount: expenseAmount,  // from display
                    PercentPayout: newpercentPayout,
                    PayoutAmount: payoutAmount      // from display
                };
            });

            fetch(`${baseUrl}/Report/SaveAdjustedPayoutBatch`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken':
                        document.querySelector('input[name="__RequestVerificationToken"]')?.value
                },
                body: JSON.stringify(payload)
            })
            .then(res => res.json())
            .then(data => {
                if (data.success) {
                    alert('All rows saved successfully!');
                } else {
                    alert(data.message || 'Save failed');
                }
            })
            .catch(err => {
                console.error(err);
                alert('Error saving data');
            });
        },

        fetchDownlines(fromDate = null, toDate = null) {
                    this.isLoading = true;
        
                    const today = moment().format('YYYY-MM-DD');
                    const startDate = fromDate || today;
                    const endDate = toDate || today;
        
                    axios.get(`${this.BASE_URL}/Report/GetDetail`, {
                        params: {
                            parentMemberId: this.userId,
                            dateFrom: endDate,
                            dateEnd: endDate,
                            currencyId: this.baseCurrency,
                            loggingMemberId: this.userId
                        }
                    })
                    .then(response => {
                        this.isLoading = false;
        
                        const data = response.data;
                        //console.log(response.data);
                        if (Array.isArray(data)) {
                            // Map each row to ensure it has all required properties
                            this.downlines = data.map(row => ({
                                MemberId: row.memberId || '',
                                LoginUsername: row.loginUsername || '',
                                Agent_PT: row.agent_PT != null ? row.agent_PT : 0,
                                StakeAmount: row.stakeAmount != null ? row.stakeAmount : 0,
                                PayoutAmount: row.payoutAmount != null ? row.payoutAmount : 0,
                                Gross: row.gross != null ? row.gross : 0,
                                ExpensesAmount: row.expensesAmount != null ? row.expensesAmount : 0,
                                Net: row.net != null ? row.net : 0,
                                PT_Amount: row.pT_Amount != null ? row.pT_Amount : 0
                            }));
                            this.expandedMembers = new Set(this.downlines.map(d => d.MemberId));
                            this.downlines.forEach(d => {
                                const selectedDate = this.$refs.datepickertodate?.toDate || null;
                                this.fetchMemberDetails(d.MemberId, selectedDate, selectedDate);
                            });
                        } else {
                            this.downlines = [];
                        }
        
                        // Optional: store member details if needed
                        this.memberlist = data;
                    })
                    .catch(err => {
                        this.isLoading = false;
                        this.downlines = [];
                        console.error(err);
                    });
                },
        
                toggleDetails(memberId) {
                    if (this.expandedMembers.has(memberId)) {
                        // Collapse row
                        this.expandedMembers.delete(memberId);
                    } else {
                        // Expand row
                        this.expandedMembers.add(memberId);
                        const selectedDate = this.$refs.datepickertodate?.toDate || null;
        
                        // 🔥 Always fetch data from the controller, even if previously loaded
                        this.fetchMemberDetails(memberId, selectedDate, selectedDate);
                    }
        
                    // Force Vue to update the Set
                    this.expandedMembers = new Set(this.expandedMembers);
                },
        
        
        
                fetchMemberDetails(memberId, fromDate = null, toDate = null) {
                    this.isLoading = true;
        
                    const dateFrom = fromDate || moment().format('YYYY-MM-DD');
                    const dateEnd  = toDate   || moment().format('YYYY-MM-DD');
        
                    axios.get(`${this.BASE_URL}/Report/GetDetailmember`, {
                        params: {
                            MemberId: this.userId,
                            dateFrom: dateFrom,
                            dateEnd: dateEnd,
                            currencyId: this.baseCurrency,
                            loggingMemberId: this.userId
                        }
                    })
                    .then(res => {
                        this.isLoading = false;
                        const grouped = {};
                        if (Array.isArray(res.data)) {
                            res.data.forEach(item => {
                                const id = item.memberId;
                                if (!grouped[id]) {
                                    grouped[id] = [];
                                }
                                grouped[id].push(item);
                            });
                        }
                        Object.keys(grouped).forEach(id => {
                            this.$set(this.memberDetails, id, grouped[id]); });

                        //console.log(this.memberDetails);
                        //this.isLoading = false;
                        //this.$set(this.memberDetails, memberId, Array.isArray(res.data) ? res.data : []);
                        //console.log(this.memberDetails);
                    })
                    .catch(err => {
                        this.isLoading = false;
                        this.$set(this.memberDetails, memberId, []);
                        console.error(err);
                    });
                },

        
    },
    
});