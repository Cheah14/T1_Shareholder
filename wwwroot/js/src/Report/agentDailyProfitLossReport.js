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
        today.setDate(today.getDate() - 1);
        const fromDateDefault = new Date(today);
        fromDateDefault.setDate(fromDateDefault.getDate() - 30);

        // Set default date values for your date picker
        this.$refs.datepickertodate.setDefaultDateValues(fromDateDefault, today);

        // Save in Vue data
        this.fromDate = moment(fromDateDefault).format('YYYY-MM-DD');
        this.toDate = moment(today).format('YYYY-MM-DD');

        this.$nextTick(() => {
            const rows = this.$refs.datatable.data;
            this.renderProfitLossChart(rows);
            this.renderStakePieChart(rows);

            // Use Vue data properties
            this.fetchDownlines(null, this.fromDate, this.fromDate);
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
        effectiveMemberId: null, 
        downlines: [],
        profitLossChart: null,
        userId: CurrentUserId,
        vwName: 'spBO_AgentProfitLossByCategory',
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
        
        columnName: 'GCategoryId,Name,TotalStake,TotalValid,TotalPayout,Gross,TotalExpenses,Net,UrlLogo',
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
                limit: this.limit,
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

                this.$parent.renderProfitLossChart(data);
                this.$parent.renderStakePieChart(data);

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

            const datePickerTo = this.$refs.datepickertodate;
            const selectedDate = moment(datePickerTo.toDate).format('YYYY-MM-DD');

            this.searchFromDate = selectedDate;
            this.searchToDate   = selectedDate;

            // ✅ RESET expanded rows & detail data
            this.expandedMembers = new Set();
            this.memberDetails = {};

            // Build filter
            this.filter = `'${selectedDate}','${selectedDate}','${this.baseCurrency}'`;

            this.isLoading = false;
            this.$refs.datatable.refresh();

            this.$nextTick(() => {
                const rows = this.$refs.datatable.data;

                this.renderProfitLossChart(rows);
                this.renderStakePieChart(rows);

                this.fetchDownlines(null, selectedDate, selectedDate);
            });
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
            if (isNaN(numericValue)) return '0.00';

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

        renderProfitLossChart(rows) {
            if (!rows || rows.length === 0) return;

            const labels = rows.map(r => r.Name || '');

            const parseNumber = (val) => {
                if (val === null || val === undefined) return 0;
                const numericValue = parseFloat(String(val).replace(/,/g, ''));
                return isNaN(numericValue) ? 0 : numericValue;
            };

            const totalPayout = rows.map(r => parseNumber(r.TotalPayout));
            const expenses = rows.map(r => parseNumber(r.TotalExpenses));
            const net = rows.map(r => parseNumber(r.Net));

            const ctx = document.getElementById('profitLossChart');
            if (!ctx) return;

            if (this.profitLossChart) {
                this.profitLossChart.destroy();
            }

            this.profitLossChart = new Chart(ctx, {
                type: 'bar',
                data: {
                    labels,
                    datasets: [
                        {
                            label: 'Payout',
                            data: totalPayout,
                            backgroundColor: '#dc3545',
                            stack: 'pl',
                            order: 1   // bottom
                        },
                        {
                            label: 'Expenses',
                            data: expenses,
                            backgroundColor: '#ffc107',
                            stack: 'pl',
                            order: 2   // middle
                        },
                        {
                            label: 'Net',
                            data: net,
                            backgroundColor: '#6f42c1',
                            stack: 'pl',
                            order: 3   // top
                        }
                    ]
                },
                options: {
                    responsive: true,
                    plugins: {
                        legend: { position: 'top' },
                        tooltip: {
                            callbacks: {
                                label: function (ctx) {
                                    return `${ctx.dataset.label}: ${ctx.raw.toLocaleString()}`;
                                }
                            }
                        }
                    },
                    scales: {
                        x: {
                            stacked: true
                        },
                        y: {
                            stacked: true,
                            ticks: {
                                callback: value => value.toLocaleString()
                            }
                        }
                    }
                }
            });
        },

        renderStakePieChart(rows) {
            if (!rows) return;
            const PIE_COLORS = [
                '#007bff', // blue
                '#28a745', // green
                '#ffc107', // yellow
                '#dc3545', // red
                '#6f42c1', // purple
                '#20c997', // teal
                '#fd7e14', // orange
                '#6610f2', // indigo
                '#e83e8c', // pink
                '#17a2b8'  // cyan
            ];

            const labels = rows.map(r => r.Name || '');
            const parseNumber = val => {
                if (val === null || val === undefined) return 0;
                const n = parseFloat(String(val).replace(/,/g, ''));
                return isNaN(n) ? 0 : n;
            };
            let stakeData = rows.map(r => parseNumber(r.TotalStake));

            // If all values are 0, show a single slice labeled 'No Data'
            const allZero = stakeData.every(v => v === 0);
            if (allZero) {
                labels.length = 0;       // remove all labels
                labels.push('No Data');
                stakeData = [1];         // single slice
            }

            const ctx = document.getElementById('stakePieChart');
            if (!ctx) return;

            if (this.stakePieChart) {
                this.stakePieChart.destroy();
            }

            this.stakePieChart = new Chart(ctx, {
                type: 'pie',
                data: {
                    labels,
                    datasets: [{
                        data: stakeData,
                        backgroundColor: PIE_COLORS
                    }]
                },
                options: {
                    responsive: true,
                    plugins: {
                        legend: { position: 'bottom' },
                        tooltip: {
                            callbacks: {
                                label: ctx => `${ctx.label}: ${ctx.raw.toLocaleString()}`
                            }
                        }
                    }
                }
            });
        },

        fetchDownlines(parentMemberId = null, fromDate = null, toDate = null) {
            this.isLoading = true;

            const today = moment().format('YYYY-MM-DD');
            //const startDate = fromDate || today;
            //const endDate = toDate || today;

            const startDate = fromDate || this.searchFromDate || moment().format('YYYY-MM-DD');
            const endDate  = toDate   || this.searchToDate   || moment().format('YYYY-MM-DD');

            // Use the passed parentMemberId, or fallback to this.userId
            //const effectiveMemberId = parentMemberId || this.userId;
            this.effectiveMemberId = parentMemberId || this.userId;
            const effectiveMemberId = this.effectiveMemberId;

            axios.get(`${this.BASE_URL}/Report/GetDetailAgent`, {
                params: {
                    parentMemberId: effectiveMemberId,
                    dateFrom: startDate,
                    dateEnd: endDate,
                    currencyId: this.baseCurrency,
                    loggingMemberId: this.userId
                }
            })
            .then(response => {
                this.isLoading = false;

                const data = response.data;
                console.log(response.data);

                if (Array.isArray(data)) {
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
                } else {
                    this.downlines = [];
                }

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

                // 🔥 Always fetch data from the controller, even if previously loaded
                this.fetchMemberDetails(memberId, this.searchFromDate, this.searchToDate);
            }

            // Force Vue to update the Set
            this.expandedMembers = new Set(this.expandedMembers);
        },


        fetchMemberDetails(memberId, fromDate = null, toDate = null) {
            this.isLoading = true;

            let parentMemberId = this.userId;
            if (memberId === this.effectiveMemberId) {
                parentMemberId = memberId;
            }

            const dateFrom = fromDate || moment().format('YYYY-MM-DD');
            const dateEnd  = toDate   || moment().format('YYYY-MM-DD');

            axios.get(`${this.BASE_URL}/Report/GetDetailAgentDetails`, {
                params: {
                    MemberId: memberId,
                    dateFrom: dateFrom,
                    dateEnd: dateEnd,
                    currencyId: this.baseCurrency,
                    loggingMemberId: parentMemberId
                }
            })
            .then(res => {
                this.isLoading = false;

                // Check if we got any data
                if (Array.isArray(res.data) && res.data.length > 0) {
                    const grouped = {};
                    res.data.forEach(item => {
                        const id = item.memberId;
                        if (!grouped[id]) grouped[id] = [];
                        grouped[id].push(item);
                    });

                    Object.keys(grouped).forEach(id => {
                        this.$set(this.memberDetails, id, grouped[id]);
                    });
                } else {
                    // 🔹 No data returned, reset the member details for this member
                    this.$set(this.memberDetails, memberId, []);
                }
            })
            .catch(err => {
                this.isLoading = false;
                // On error, also reset the table to avoid showing stale data
                this.$set(this.memberDetails, memberId, []);
                console.error(err);
            });
        }
        // fetchMemberDetails(memberId, fromDate = null, toDate = null) {
        //     this.isLoading = true;

        //     const dateFrom = fromDate || moment().format('YYYY-MM-DD');
        //     const dateEnd  = toDate   || moment().format('YYYY-MM-DD');

        //     axios.get(`${this.BASE_URL}/Report/GetDetailAgentDetails`, {
        //         params: {
        //             MemberId: memberId,
        //             dateFrom: dateFrom,
        //             dateEnd: dateEnd,
        //             currencyId: this.baseCurrency,
        //             loggingMemberId: this.userId
        //         }
        //     })
        //     .then(res => {
        //         this.isLoading = false;
        //         this.$set(this.memberDetails, memberId, Array.isArray(res.data) ? res.data : []);
        //     })
        //     .catch(err => {
        //         this.isLoading = false;
        //         this.$set(this.memberDetails, memberId, []);
        //         console.error(err);
        //     });
        // },


        
    },
    
});