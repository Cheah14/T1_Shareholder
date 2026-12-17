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
import Swal from 'sweetalert2';
import { getVariableFromUrl } from '../../helpers/utils';
import DatePickerCombine from '../../VueComponents/DatePickerCombine';
import moment from 'moment';

Vue.use(ServerTable, {}, false, 'bootstrap4');
Vue.use(VueAxios, axios);

//const headings = JSON.parse(document.getElementById('headings').value);
const { acctype } = getVariableFromUrl();

const app = new Vue({
    el: '#app',

    created() {
        console.log('created');
        this.comColumns();
    },

    mounted() {
        console.log('mounted');
        const today = new Date();
        //const fromDate = moment().startOf('month').format('YYYY-MM-DD');  
        //const toDate = moment().endOf('month').format('YYYY-MM-DD');  
        //const picker = this.$refs.datepicker;
        //picker.fromDate = fromDate;
        //picker.toDate = toDate;

    },
    components: {
        'clip-loader': ClipLoader,
        //'date-picker-from-date': DatePickerFromDate,
        //'date-picker-to-date': DatePickerToDate,
        //'date-picker-from-date2': DatePickerFromDate2,
        //'date-picker-to-date2': DatePickerToDate2,
        'currencytable': Currencytable,
        'dialog2': Dialog2,
        'date-picker-combine': DatePickerCombine,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        memberId:"",
        accType: '',
        userList: [],
        agentpt: agentpt,
        //parentId:memberparentid,
        parentId: null, // the clicked downline parent, default null
        defaultParentId: memberparentid,
        userId: CurrentUserId,
        datefilter:"",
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
        memberwallettransfer: [],
        adjustmentValues: {},
        memberlogin: [],
        Commision:0,
        m:"",
        l:"",
        member: {},
        // VueServerTable Property Start Here
        vwName: 'spAGBO_AgentList',
        sortColumn: 'MemberId',
        filter: '',
        isLoading: false,
        isStartSearch: false,
        columnName: 'MemberId,FullName,LoginUsername,Agent_PT,DateRegister,_AccType,AccTypeDescr,ReferralCode,CreditLimit,CreditAvailable,Commission,CashBalance,CreditBalance,PointBalance,Parent_Username,Parent_FullName,PlayerCount,DownlineCount,DateLastLogin,StatusDescr,RecentActiveIP',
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
                // Use clicked parentId if exists, otherwise use defaultParentId
                const filterParentId = this.$parent.parentId || this.$parent.userId;
                //console.log(filterParentId);
                // Default
                //const fromDate = moment().startOf('month').format('YYYY-MM-DD');  
                //const toDate = moment().endOf('month').format('YYYY-MM-DD');  

                const params = {
                    table_name: this.$parent.vwName,
                    column_name: this.$parent.columnName,
                    custom_filter: (this.$parent.filter === ''
                                    ? [
                                        `'${this.$parent.datefilter || 'L'}'`,
                                        //`'${fromDate} 00:00:00.000'`,
                                        //`'${toDate} 23:59:59.000'`,
                                        `'${this.$parent.loginUserName || ''}'`,
                                        `'${this.$parent.fullName || ''}'`,
                                        `'${this.$parent.referralCode || ''}'`,
                                        `'${this.$parent.directUpline || ''}'`,
                                        `'${this.$parent.status || '-'}'`,
                                        `${filterParentId}`
                                      ].join(',')
                                    : this.$parent.filter),
                    sort_column: this.$parent.sortColumn,
                    page: this.page,
                    limit: this.limit,
                    orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
                    ascending: this.orderBy['descending'] ? 1 : 0,
                    customQueries: this.customQueries,
                    //parentId: this.$parent.parentId
                };
                return this.axios.get(`${baseUrl}/API/SearchList_SP/`, {
                    params: params 
                }).catch(function (e) {
                    this.$parent.isLoading = false;
                    this.dispatch('error', e);
                }.bind(this));
            },
            // requestFunction: function (data) {
            //     this.$parent.isLoading = true;

            //     const filterParentId = this.$parent.parentId || this.$parent.userId;
            //     const fromDate = moment().startOf('month').format('YYYY-MM-DD');  
            //     const toDate = moment().endOf('month').format('YYYY-MM-DD');  

            //     // Build filters object
            //     const filters = {
            //         datefilter: this.$parent.datefilter || 'L',
            //         fromDate: `${fromDate} 00:00:00.000`,
            //         toDate: `${toDate} 23:59:59.000`,
            //         loginUserName: this.$parent.loginUserName || '',
            //         fullName: this.$parent.fullName || '',
            //         referralCode: this.$parent.referralCode || '',
            //         directUpline: this.$parent.directUpline || '',
            //         status: this.$parent.status || '-',
            //         parentId: filterParentId
            //     };

            //     // Encode filters as Base64
            //     const queryToken = btoa(unescape(encodeURIComponent(JSON.stringify(filters))));

            //     // Build POST payload
            //     const payload = {
            //         viewKey: 'AgentList',
            //         queryToken: queryToken,
            //         sortColumn: this.$parent.sortColumn,
            //         column_name: this.$parent.columnName,
            //         page: this.page,
            //         limit: this.limit,
            //         orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.sortColumn,
            //         ascending: this.orderBy['descending'] ? 1 : 0,
            //         filters: filters   // <--- include filters explicitly
            //     };

            //     return this.axios.post(`${baseUrl}/API/SearchList_SPExtra/`, payload)
            //         .then(resp => {
            //             this.$parent.isLoading = false;
            //             return resp;
            //         })
            //         .catch(e => {
            //             this.$parent.isLoading = false;
            //             this.dispatch('error', e);
            //         });
            // },
            // add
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
        },

    },
    methods: {
        comColumns(is_action = false, hiddenColumns = []) {
            //, hiddenColumns = []
            let columnNameArr = this.columnName.split(',');
            if (is_action) {
                columnNameArr.unshift('Actions');
            }
            //columnNameArr.shift();
            hiddenColumns.forEach(column => {
                const columnIndex = columnNameArr.indexOf(column);
                if (columnIndex !== -1) {
                    columnNameArr.splice(columnIndex, 1);
                }
              });
              columnNameArr.unshift('Seq');
            return columnNameArr;
        },
        userDetail(memberid) {
            this.isLoading = true;

            Promise.all([
                axios.get(`${baseUrl}/API/GetMemberDetail`, { params: { memberId: memberid } }),
                axios.get(`${baseUrl}/API/GetMemberSession`, { params: { memberId: memberid } }),
                axios.get(`${baseUrl}/API/GetMemberWalletTransfer`, { params: { memberId: memberid } })
            ])
            .then(([detailResponse, loginResponse, walletTransfer]) => {
                this.memberlist = detailResponse.data;
                this.memberlogin = loginResponse.data;
                this.memberwallettransfer = walletTransfer.data;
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
        handleSelectChange(selectedValue) {
            if (this.$refs.datatable) {
                this.$refs.datatable.setLimit(parseInt(selectedValue));
            }
            //console.log('Selected value:', selectedValue);
        },
        redirectToEditPage(memberId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/AgentAgent/Edit/' + memberId, '_blank');
            this.isLoading = false;
        },
        onSearch() {
            this.isLoading = true;
            this.filter = "";
            //let fromDate = this.$refs.datepickerfromdate.fromDate;
            //let toDate =  this.$refs.datepickertodate.toDate;
            this.datefilter = this.$refs.datefilter.value;
            this.username = this.$refs.loginUserName.value;
            this.fullName = this.$refs.fullName.value;
            this.referralCode = this.$refs.referralCode.value;
            this.directUpline = this.$refs.directUpline.value;
            this.status = this.$refs.status.value;
            //const picker = this.$refs.datepicker;
            //const fromDate = picker.fromDate;
            //const toDate = picker.toDate;

            // ✅ NO trailing comma
            this.filter = [
                `'${this.datefilter || 'L'}'`,
                //`'${fromDate} 00:00:00.000'`,
                //`'${toDate} 23:59:59.000'`,
                `'${this.username || ''}'`,
                `'${this.fullName || ''}'`,
                `'${this.referralCode || ''}'`,
                `'${this.directUpline || ''}'`,
                `'${this.status || '-'}'`,
                `${this.userId}`
            ].join(',');

            console.log(this.filter)
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.datefilter = '';
            this.loginUserName = '';
            this.fullName = '';
            this.referralCode = '';
            this.directUpline = '';
            this.status = '';
            //this.fromDate = '';
            //this.toDate = '';

            this.$refs.datefilter.value = 'L';
            this.$refs.loginUserName.value = '';
            this.$refs.fullName.value = '';
            this.$refs.referralCode.value = '';
            this.$refs.directUpline.value = '';
            this.$refs.status.value = '';
            this.$refs.datepicker.reset();
        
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
        openAdjustmentModal(memberId, loginUsername) {
            const currentUser = this.currentUser;
            const maskedUsername = this.maskFirstHalf(loginUsername);
            Swal.fire({
                title: Transfer_Balance,
                html: `
                    <div class="mb-2">${From} ${currentUser} ${To} ${maskedUsername}</div>
                    <div class="row">
                        <div class="col-12">
                            <label>${TransferIn}</label>
                        </div>   
                    </div>
                    <input type="text" id="adjustmentInput" class="swal2-input" placeholder="0" inputmode="decimal">
                `,
                showCancelButton: true,
                confirmButtonText: Proceed,
                cancelButtonText: Cancel,
                didOpen: () => {
                    const inputField = document.getElementById('adjustmentInput');
                    inputField.addEventListener('input', (event) => {
                        // Only allow numbers and one decimal point
                        event.target.value = event.target.value.replace(/[^0-9.]+/, '');
                        const parts = event.target.value.split('.');
                        if (parts.length > 2) {
                            event.target.value = `${parts[0]}.${parts[1]}`;
                        }
                    });
                },
                preConfirm: () => {
                    const adjustmentValue = document.getElementById('adjustmentInput').value.trim();

                    if (!/^\d+(\.\d+)?$/.test(adjustmentValue)) {
                        Swal.showValidationMessage(Please_Enter_Valid_Number);
                        return false;
                    }

                    // Always '+' for TransferIn
                    const adjustmentType = '+';
                    return { adjustmentType, adjustmentValue };
                }
            }).then((result) => {
                if (result.isConfirmed) {
                    const { adjustmentType, adjustmentValue } = result.value;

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
                                adjustmentType // always '+'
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

        moneyFormat(price, sign = '') {
            const truncatedValue = Math.trunc(parseFloat(price) * 100) / 100;
            const pieces = truncatedValue.toFixed(2).split('');
            const decimalIndex = pieces.indexOf('.');
        
            let ii = decimalIndex - 3; 
            while (ii > 0) {
                pieces.splice(ii, 0, ',');
                ii -= 3;
            }
        
            let returnValue = pieces.join('');
            if (returnValue.indexOf('-') === 0 && returnValue.indexOf(',') === 1) {
                returnValue = '-' + returnValue.substring(2, returnValue.length);
            }
        
            return sign + returnValue;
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

        viewmemberdownline(memberId) {
            const url = `${this.BASE_URL}/AgentMember/Index/?parentId=${memberId}`;
            window.open(url, '_self'); // use _blank if you want new tab
        },

        // openAgentPTModal(memberId, loginUsername) {
        //     let adjustmentType = null; 
        //     const currentUser = this.currentUser;
        
        //     Swal.fire({
        //         title: Transfer_Balance,
        //         html: `
        //             <div class-"row">${From} ${currentUser} ${To} ${loginUsername}</div>
        //             <input type="text" id="adjustmentInput" class="swal2-input" placeholder="0" inputmode="decimal">
        //             <br/>
        //             <div class="row">
        //                 <div class="col-12">
        //                     <button type="button" id="TransferIn" class="selectable-button form-control" value="+">${TransferIn}</button>
        //                 </div>
        //             </div>
        //         `,
        //         showCancelButton: true,
        //         confirmButtonText: Proceed,
        //         cancelButtonText: Cancel,
        //         didOpen: () => {
        //             document.getElementById('TransferIn').addEventListener('click', () => {
        //                 adjustmentType = '+';
        //                 document.getElementById('TransferIn').classList.add('selected');
        //                 document.getElementById('TransferOut').classList.remove('selected');
        //             });
        
        //             document.getElementById('TransferOut').addEventListener('click', () => {
        //                 adjustmentType = '-';
        //                 document.getElementById('TransferOut').classList.add('selected');
        //                 document.getElementById('TransferIn').classList.remove('selected');
        //             });
        
        //             const inputField = document.getElementById('adjustmentInput');
        //             inputField.addEventListener('input', (event) => {
        //                 event.target.value = event.target.value.replace(/[^0-9.]+/, '');
        //                 const parts = event.target.value.split('.');
        //                 if (parts.length > 2) {
        //                     event.target.value = `${parts[0]}.${parts[1]}`;
        //                 }
        //             });
        //         },
        //         preConfirm: () => {
        //             const adjustmentValue = document.getElementById('adjustmentInput').value;
        //             const isValid = /^\d+(\.\d+)?$/.test(adjustmentValue);
        //             if (!isValid) {
        //                 Swal.showValidationMessage(Please_Enter_Valid_Number);
        //                 return false;
        //             }
        //             if (!adjustmentType) {
        //                 Swal.showValidationMessage(Please_Select_Transfer_In_Out);
        //                 return false;
        //             }
        
        //             return { adjustmentType, adjustmentValue };
        //         }
        //     }).then((result) => {
        //         if (result.isConfirmed) {
        //             const { adjustmentType, adjustmentValue } = result.value;
        
        //             Swal.fire({
        //                 title: Confirm_Transfer,
        //                 text: Are_you_sure,
        //                 icon: 'warning',
        //                 showCancelButton: true,
        //                 confirmButtonText: Yes_Transfer,
        //                 cancelButtonText: Cancel,
        //             }).then((confirmationResult) => {
        //                 if (confirmationResult.isConfirmed) {
        //                     //console.log('Transfer confirmed.');

        //                     axios.post(`${baseUrl}/AgentMember/UpdateAgent`, {
        //                         memberId: memberId,
        //                         adjustmentValue: adjustmentValue,
        //                     }, {
        //                         headers: {
        //                             'Content-Type': 'application/json'
        //                         }
        //                     })
        //                     .then(response => {
        //                         if (response.data.success) {
        //                             Swal.fire({
        //                                 title: Success,
        //                                 text: Balance_transfer_successfully,
        //                                 icon: 'success',
        //                                 confirmButtonText: Close
        //                             }).then(() => {
        //                                 location.reload();
        //                             });
        //                         } else {
        //                             Swal.fire({
        //                                 title: Error1,
        //                                 text: `${response.data.message}`,
        //                                 icon: 'error',
        //                                 confirmButtonText: Close
        //                             }).then(() => {
        //                                 //location.reload();
        //                             });
        //                         }
        //                     })
        //                     .catch(error => {
        //                         console.error(error);
        //                         Swal.fire({
        //                             title: Error1,
        //                             text: Error_Occur ,
        //                             icon: 'error',
        //                             confirmButtonText: Close
        //                         }).then(() => {
        //                             //location.reload();
        //                         });
        //                     });
        //                 }
        //             });
        //         }
        //     });
        // },

        openAgentPTModal(memberId, loginUsername) {
                    axios.get(`${baseUrl}/AgentAgent/GetGameCategories`, {
                        params: { memberId: memberId } // optional
                    })
                    .then(response => {
                        const gameCategories = response.data.gameCategoryModel || [];
                        const memberPackages = response.data.memberPackageModel || [];

                        let value = agentpt * 100;
                        let displayValue = Number.isInteger(value) ? value : value.toFixed(2);
                        let gameCategoryHtml = '';

                        if (gameCategories.length > 0) {

                            gameCategories.forEach((gc, index) => {
                                // Try to find a matching member package for this GCategoryId
                                const memberPackage = memberPackages.find(mp => mp.GCategoryId === gc.GCategoryId);
                                
                                // If found, use its Agent_PT, otherwise default to 0
                                const agentPtValue = memberPackage ? memberPackage.agent_PT * 100 : 0;

                                gameCategoryHtml += `
                                    <div class="d-flex align-items-center mb-1" style="font-size:0.85rem;">
                                        <div style="flex: 1; padding-right:4px;">${gc.name}</div>
                                        <div style="flex: 1; padding-left:4px; display:flex; align-items:center;">
                                            <input type="number" class="swal2-input game-pt-input" 
                                                id="gamePtInput${index}" readonly value="${agentPtValue}" 
                                                style="font-size:0.8rem; padding:2px 4px; height:22px; margin:0;"/> 
                                            &nbsp;/ ${displayValue}
                                        </div>
                                    </div>
                                `;
                            });

                        } else {
                            gameCategoryHtml = '<div class="row mb-2" style="font-size:0.85rem;">No game categories found</div>';
                        }
        
                // Show SweetAlert modal
                Swal.fire({
                    title: Add_Agent,
                    html: `
                        <div class="row mb-2" style="font-size:0.85rem;">${Update} ${Agent} PT</div>
                        <div class="row align-items-center mt-2 mb-2" style="font-size:0.85rem;">
                            <div class="col-6" style="padding-right:5px;">
                                <label class="mb-0">All (%)</label>
                            </div>
                            <div class="col-6" style="padding-left:5px;">
                                <input type="number" id="adjustmentInput" class="swal2-input" placeholder="0" 
                                       inputmode="decimal" style="font-size:0.85rem; padding:0.25rem 0.5rem; height:auto;"> / ${displayValue}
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
        
                            axios.post(`${baseUrl}/AgentAgent/UpdateAgent`, {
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