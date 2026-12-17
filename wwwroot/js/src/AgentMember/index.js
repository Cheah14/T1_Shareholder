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
import moment from 'moment';

Vue.use(ServerTable, {}, false, 'bootstrap4');
Vue.use(VueAxios, axios);

//const headings = JSON.parse(document.getElementById('headings').value);

const app = new Vue({
    el: '#app',

    created() {
        this.comColumns();
        const urlParams = new URLSearchParams(window.location.search);
        const parentIdFromUrl = urlParams.get('parentId');

        if (parentIdFromUrl) {
            this.parentId = parentIdFromUrl;
        } else {
            this.parentId = this.defaultParentId;
        }
    },

    mounted() {
        const today = new Date();
        // const fromDate = moment().startOf('month').format('YYYY-MM-DD');  
        // const toDate = moment().endOf('month').format('YYYY-MM-DD');  
        // const picker = this.$refs.datepicker;
        // picker.fromDate = fromDate;
        // picker.toDate = toDate;
    },
    components: {
        'clip-loader': ClipLoader,
        // 'date-picker-from-date': DatePickerFromDate,
        // 'date-picker-to-date': DatePickerToDate,
        // 'date-picker-from-date2': DatePickerFromDate2,
        // 'date-picker-to-date2': DatePickerToDate2,
        'currencytable': Currencytable,
        'dialog2': Dialog2,
        'date-picker-combine': DatePickerCombine,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        memberId:"",
        //parentId: memberparentid,
        parentId: null, // the clicked downline parent, default null
        defaultParentId: memberparentid,
        currentUser: currentUsername,
        userId: CurrentUserId,
        agentpt: agentpt,
        remark: remark,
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
        datefilter:"",
        recentActiveIP:"",
        registerIP:"",
        memberlist: {},
        memberlogin: [],
        memberwallettransfer: [],
        memberwallet: [],
        membercommision: [],
        m:"",
        l:"",
        member: {},
        // VueServerTable Property Start Here
        vwName: 'spAGBO_AgentMember',
        sortColumn: 'DateLastLogin',
        filter: '',
        isLoading: false,
        isStartSearch: false,
        columnName: 'MemberId,FullName,LoginUsername,DateRegister,MobileNo,EmailAddr,MemberRankDescr,ReferralRankName,AccTypeDescr,ReferralCode,RiskTagDescr,RiskTagColorHex,CurrencyId,WinLimit,CreditLimit,Commission,CashBalance,CreditBalance,PointBalance,Parent_Username,Parent_FullName,Parent_MobileNo,Parent_EmailAddr,TotalDownlines,DateLastLogin,RecentActiveIP,StatusDescr',
        options: {
            //headings: headings,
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
                let customFilter = this.$parent.filter;
                //const fromDate = moment().startOf('month').format('YYYY-MM-DD');  
                //const toDate = moment().endOf('month').format('YYYY-MM-DD'); 
                const filterParentId = this.$parent.parentId || this.$parent.userId;
                console.log(filterParentId);
                const params = {
                    table_name: this.$parent.vwName,
                    column_name: this.$parent.columnName,
                    custom_filter: (this.$parent.filter === ''
                                    ? [
                                        `'${this.$parent.loginUserName || ''}'`,
                                        `'${this.$parent.fullName || ''}'`,
                                        `${filterParentId}`
                                      ].join(',')
                                    : this.$parent.filter),
                    sort_column: this.$parent.sortColumn,
                    page: this.page,
                    limit: this.limit,
                    orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
                    ascending: this.orderBy['descending'] ? 1 : 0,
                    customQueries: this.customQueries,
                    username: this.$parent.loginUserName
                };
                return this.axios.get(`${baseUrl}/API/SearchList_SP/`, {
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
                if (!isObjectEmpty(data) && resp.data.data.length > 4) {
                    const page = this.page;
                    const limit = this.limit;
                    for (let i = 0; i < data.length; i++) {
                        if (data[i].Commission !== undefined && data[i].Commission !== null) {
                            const CommissionValue = parseFloat(data[i].Commission);
                            if (!isNaN(CommissionValue)) {
                                data[i].Commission = (CommissionValue * 100).toFixed(2);
                            } else {
                                console.warn(`Commission is not a valid number for index ${i}:`, data[i].Commission);
                            }
                        } else {
                            console.warn(`Missing Commission for index ${i}`, data[i]);
                        }
                        data[i].Seq = ((page - 1) * limit) + i + 1;
                    }
                }         
                //console.log(data);
                return {
                    data: (isObjectEmpty(data) || resp.data.data.length === 4) ? [] : data,
                    count: resp.data.count
                }
            },
            // responseAdapter: function(resp) {
            //     this.$parent.isLoading = false;
            //     const data = JSON.parse(resp.data.data);
            //     //console.log(data);
            //     return {
            //         data: (isObjectEmpty(data) || resp.data.data.length === 4) ? [] : data,
            //         count: resp.data.count
            //     }
            // },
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
              columnNameArr.unshift('Seq');
            return columnNameArr;
        },
        handleSelectChange(selectedValue) {
            if (this.$refs.datatable) {
                this.$refs.datatable.setLimit(parseInt(selectedValue));
            }
            //console.log('Selected value:', selectedValue);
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
        //         //console.log(response.data);
        //     })
        //     .catch(error => {
        //         this.isLoading = false;
        //         console.log(error)
        //     })
        // },
        userDetail(memberid) {
            this.isLoading = true;

            Promise.all([
                axios.get(`${baseUrl}/API/GetMemberDetail`, { params: { memberId: memberid } }),
                axios.get(`${baseUrl}/API/GetMemberSession`, { params: { memberId: memberid } }),
                axios.get(`${baseUrl}/API/GetMemberWalletTransfer`, { params: { memberId: memberid } }),
                axios.get(`${baseUrl}/API/GetMemberCommision`, { params: { memberId: memberid } })
            ])
            .then(([detailResponse, loginResponse, walletTransfer, commisionResponse]) => {
                this.memberlist = detailResponse.data;
                this.memberlogin = loginResponse.data;
                this.memberwallettransfer = walletTransfer.data;
                this.membercommision = commisionResponse.data
                //console.log('Member wallet Response:', walletTransfer.data);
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


        redirectToEditPage(memberId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/AgentMember/Edit/' + memberId, '_blank');
            this.isLoading = false;
        },

        onSearch() {
            this.isLoading = true;
            this.filter = "";
            //this.datefilter = this.$refs.datefilter.value;
            this.username = this.$refs.loginUserName.value;
            this.fullName = this.$refs.fullName.value;
            //this.referralCode = this.$refs.referralCode.value;
            //this.directUpline = this.$refs.directUpline.value;
            //this.status = this.$refs.status.value;
            //const picker = this.$refs.datepicker;
            //const fromDate = picker.fromDate;
            //const toDate = picker.toDate;

            // ✅ NO trailing comma
            this.filter = [
                //`'${this.datefilter || 'L'}'`,
                //`'${fromDate} 00:00:00.000'`,
                //`'${toDate} 23:59:59.000'`,
                `'${this.username || ''}'`,
                `'${this.fullName || ''}'`,
                //`'${this.referralCode || ''}'`,
                //`'${this.directUpline || ''}'`,
                //`'${this.status || '-'}'`,
                `${this.userId}`
            ].join(',');

            //console.log(this.filter)
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            //this.datefilter = '';
            this.loginUserName = '';
            this.fullName = '';
            //this.referralCode = '';
            //this.directUpline = '';
            //this.status = '';
            //this.fromDate = '';
            //this.toDate = '';

            //this.$refs.datefilter.value = 'L';
            this.$refs.loginUserName.value = '';
            this.$refs.fullName.value = '';
            //this.$refs.referralCode.value = '';
            //this.$refs.directUpline.value = '';
            //this.$refs.status.value = '';
            //this.$refs.datepicker.reset();
        
            this.parentId = null; 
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
        // moneyFormat(price, sign = '') {
        //     const truncatedValue = Math.trunc(parseFloat(price) * 100) / 100;
    
        //     const pieces = truncatedValue.toFixed(2).split('');
        //     let ii = pieces.length - 3
        //     while (ii > 0) {
        //         pieces.splice(ii, 0, ',');
        //         ii -= 3;
        //     }
        //     let returnValue = pieces.join('');
        
        //     if (returnValue.indexOf("-") === 0 && returnValue.indexOf(",") === 1) 
        //     {
        //         returnValue = '-' + returnValue.substring(2, returnValue.length);
        //     }
        //     return sign + returnValue
        // },
        moneyFormat(price, sign = '') {
            const truncatedValue = Math.trunc(parseFloat(price) * 100) / 100;
            const [integerPart, decimalPart] = truncatedValue.toFixed(2).split('.');
            const formattedInteger = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
            let returnValue = `${formattedInteger}.${decimalPart}`;
        
            if (truncatedValue < 0 && formattedInteger.indexOf(',') === 0) {
                returnValue = '-' + returnValue.substring(2);
            }
        
            return sign + returnValue;
        },
        openAdjustmentModal(memberId, loginUsername, currencyId) {
            const currentUser = this.currentUser;
            const remarkLabel = this.remark;

            Swal.fire({
                title: Transfer_Balance,
                html: `
                    <div class="row mb-2">${From} ${currentUser} ${To} ${loginUsername}</div>
                    <div class="row">
                        <div class="col-12">
                            <label>${TransferIn}</label>
                        </div>   
                    </div>
                    <input type="text" id="adjustmentInput" class="swal2-input" placeholder="0" inputmode="decimal">
                    <br/>
                    <div class="row">
                        <label for="Remark" class="col-3">${remarkLabel} :</label>
                        <div class="col-12">
                            <textarea type="text" class="form-control" id="Remark" name="Remark"></textarea>
                        </div>
                    </div>
                `,
                showCancelButton: true,
                confirmButtonText: Proceed,
                cancelButtonText: Cancel,
                didOpen: () => {
                    const inputField = document.getElementById('adjustmentInput');
                    inputField.addEventListener('input', (event) => {
                        // Only allow numbers and one decimal
                        event.target.value = event.target.value.replace(/[^0-9.]+/, '');
                        const parts = event.target.value.split('.');
                        if (parts.length > 2) {
                            event.target.value = `${parts[0]}.${parts[1]}`;
                        }
                    });
                },
                preConfirm: () => {
                    const adjustmentValue = document.getElementById('adjustmentInput').value.trim();
                    const remarkValue = document.getElementById('Remark').value.trim();
                    
                    if (!/^\d+(\.\d+)?$/.test(adjustmentValue)) {
                        Swal.showValidationMessage(Please_Enter_Valid_Number);
                        return false;
                    }

                    // Always use '+' for adjustment
                    const adjustmentType = '+';

                    return { adjustmentType, adjustmentValue, remarkValue };
                }
            }).then((result) => {
                if (result.isConfirmed) {
                    const { adjustmentType, adjustmentValue, remarkValue } = result.value;

                    Swal.fire({
                        title: Confirm_Transfer,
                        text: Are_you_sure,
                        icon: 'warning',
                        showCancelButton: true,
                        confirmButtonText: Yes_Transfer,
                        cancelButtonText: Cancel,
                    }).then((confirmationResult) => {
                        if (confirmationResult.isConfirmed) {
                            axios.post(`${baseUrl}/API/AdjustBalance`, {
                                memberId,
                                adjustmentValue,
                                adjustmentType, // always '+'
                                currencyId,
                                remark: remarkValue
                            }, {
                                headers: { 'Content-Type': 'application/json' }
                            })
                            .then(response => {
                                if (response.data.success) {
                                    Swal.fire({
                                        title: Success,
                                        text: Balance_transfer_successfully,
                                        icon: 'success',
                                        confirmButtonText: Close
                                    }).then(() => location.reload());
                                } else {
                                    Swal.fire({
                                        title: Error1,
                                        text: response.data.message,
                                        icon: 'error',
                                        confirmButtonText: Close
                                    });
                                }
                            })
                            .catch(error => {
                                console.error(error);
                                Swal.fire({
                                    title: Error1,
                                    text: Error_Occur,
                                    icon: 'error',
                                    confirmButtonText: Close
                                });
                            });
                        }
                    });
                }
            });
        },

        maskHalf(text) {
            if (!text) return '';
            const len = text.length;
            const half = Math.ceil(len / 2); // round up
            return text.slice(0, half) + '*'.repeat(len - half);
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

        viewdownline(memberId) {
            this.parentId = memberId; // clicked downline
            this.$refs.datatable.refresh();
        },

        openAgentPTModal(memberId, loginUsername) {
            axios.get(`${baseUrl}/AgentMember/GetGameCategories`, {
                params: { memberId: memberId } // optional
            })
            .then(response => {
                const gameCategories = response.data || [];
                let value = agentpt * 100;
                let displayValue = Number.isInteger(value) ? value : value.toFixed(2);
                let gameCategoryHtml = '';
                if (gameCategories.length > 0) {
                    gameCategories.forEach((gc, index) => {

            gameCategoryHtml += `
                    <div class="d-flex align-items-center mb-1" style="font-size:0.85rem;">
                        <div style="flex: 1; padding-right:4px;">${gc.name}</div>
                        <div style="flex: 1; padding-left:4px; display:flex; align-items:center;">
                            <input type="number" class="swal2-input game-pt-input" 
                                id="gamePtInput${index}" readonly value="${gc.Agent_PT * 100}" 
                                style="font-size:0.8rem; padding:2px 4px; height:22px; margin:0;"/> 
                            &nbsp;/ ${displayValue}
                        </div>
                    </div>
                `;
        });

        } else {
            gameCategoryHtml = '<div class="row mb-2" style="font-size:0.85rem;">No game categories found</div>';
        }

        let dropdownOptions = '';
        for (let i = displayValue; i >= 0; i -= 5) {
            dropdownOptions += `<option value="${i}">${i}</option>`;
        }

        // Show SweetAlert modal
        Swal.fire({
            title: Add_Agent,
            html: `
                <div class="row mb-2" style="font-size:0.85rem;">${Update} ${loginUsername} ${To} ${Agent}</div>
                <div class="row align-items-center mt-2 mb-2" style="font-size:0.85rem;">
                    <div class="col-6" style="padding-right:5px;">
                        <label class="mb-0">All (%)</label>
                    </div>
                    <div class="col-6" style="padding-left:5px;">
                        <select id="adjustmentInput" class="swal2-input" 
                                style="font-size:0.85rem; padding:0.25rem 0.5rem; height:auto; width:130;">
                            ${dropdownOptions}
                        </select> / ${displayValue}
                    </div>
                </div>
                ${gameCategoryHtml}
            `,
            showCancelButton: true,
            confirmButtonText: Proceed,
            cancelButtonText: Cancel,
            customClass: {
                popup: 'custom-swal-wide', // apply a wider style
            },
            didOpen: () => {
            const allInput = document.getElementById('adjustmentInput');

            allInput.addEventListener('input', (event) => {
                // Remove invalid characters
                event.target.value = event.target.value.replace(/[^0-9.]+/, '');

                // Allow only one decimal point
                const parts = event.target.value.split('.');
                if (parts.length > 2) {
                    event.target.value = `${parts[0]}.${parts[1]}`;
                }

                // Clamp the value to displayValue
                const numericValue = parseFloat(event.target.value) || 0;
                if (numericValue > displayValue) {
                    event.target.value = displayValue;
                }

                // Populate all readonly game inputs with the same value
                const gameInputs = document.querySelectorAll('.game-pt-input');
                gameInputs.forEach(input => {
                    input.value = event.target.value;
                });
            });
        },

            preConfirm: () => {
                const adjustmentValue = document.getElementById('adjustmentInput').value;
                const numericValue = parseFloat(adjustmentValue);

                if (isNaN(numericValue)) {
                    Swal.showValidationMessage(Please_Enter_Valid_Number);
                    return false;
                }

                return { adjustmentValue: numericValue / 100 }; // convert % to decimal
            }
            }).then((result) => {
                if (result.isConfirmed) {
                    const { adjustmentValue } = result.value;

                    axios.post(`${baseUrl}/AgentMember/UpdateAgent`, {
                        memberId: memberId,
                        adjustmentValue: adjustmentValue,
                    })
                    .then(response => {
                        if (response.data.success) {
                            Swal.fire({
                                title: Success,
                                text: Balance_transfer_successfully,
                                icon: 'success',
                                confirmButtonText: Close
                            }).then(() => location.reload());
                        } else {
                            Swal.fire({
                                title: Error1,
                                text: response.data.message,
                                icon: 'error',
                                confirmButtonText: Close
                            });
                        }
                    })
                    .catch(error => {
                        console.error(error);
                        Swal.fire({
                            title: Error1,
                            text: Error_Occur,
                            icon: 'error',
                            confirmButtonText: Close
                        });
                    });
                }
            });

        })
        .catch(err => {
            console.error('Error fetching game categories:', err);
            Swal.fire({
                title: Error1,
                text: Error_Occur,
                icon: 'error',
                confirmButtonText: Close
            });
        });
    }




    }
});