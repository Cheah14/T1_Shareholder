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

const headings = JSON.parse(document.getElementById('headings').value);
const { acctype } = getVariableFromUrl();

const app = new Vue({
    el: '#app',

    created() {
        console.log('created');
        this.comColumns();
    },

    mounted() {
        const today = new Date();
        const fromDate = moment().startOf('month').format('YYYY-MM-DD');  
        const toDate = moment().endOf('month').format('YYYY-MM-DD');  
        const picker = this.$refs.datepicker;
        picker.fromDate = fromDate;
        picker.toDate = toDate;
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
        accType: '',
        userList: [],
        parentId: null, // the clicked downline parent, default null
        defaultParentId: "",
        //parentId:memberparentid,
        currentUser: currentUsername,
        userId: CurrentUserId,
        loginUserName:"",
        fullName:"",
        accTypeDescr:"",
        accModeDescr:"",
        status:"",
        datefilter:"",
        dateLastLogin:"",
        dateRegister:"",
        referralCode:"",
        memberRank:"",
        uplineUsername:"",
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
        //vwName: 'vwBO_MemberAgent',
        vwName: 'spBO_MemberAgent',
        sortColumn: 'MemberId',
        filter: '',
        isLoading: false,
        isStartSearch: false,
        columnName: 'MemberId,LoginUsername,FullName,MobileNo,_AccType,AccTypeDescr,ReferralCode,CreditLimit,CreditAvailable,Commission,CashBalance,VaultBalance,CreditBalance,PointBalance,Parent_Username,DownlineCount,PlayerCount,DateRegister,DateLastLogin,StatusDescr,Agent_PT,RecentActiveIP',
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
                let customFilter = this.$parent.filter;

                // Default
                const fromDate = moment().startOf('month').format('YYYY-MM-DD');  
                const toDate = moment().endOf('month').format('YYYY-MM-DD');  

                const filterParentId = this.$parent.parentId || this.$parent.defaultParentId;

                const params = {
                    table_name: this.$parent.vwName,
                    column_name: this.$parent.columnName,
                    //custom_filter: customFilter,
                    custom_filter: (this.$parent.filter === ''
                                    ? [
                                        `'${this.$parent.datefilter || 'L'}'`,
                                        `'${fromDate} 00:00:00.000'`,
                                        `'${toDate} 23:59:59.000'`,
                                        `'${this.$parent.loginUserName || ''}'`,
                                        `'${this.$parent.fullName || ''}'`,
                                        `'${this.$parent.referralCode || ''}'`,
                                        `'${this.$parent.uplineUsername || ''}'`,
                                        `'${this.$parent.status || '-'}'`,
                                        `${this.$parent.userId}`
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
                return this.axios.get(`${baseUrl}/API/SearchList_SP`, {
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
            window.open(this.BASE_URL + '/Agent/Edit/' + memberId, '_blank');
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
            this.uplineUsername = this.$refs.uplineUsername.value;
            this.status = this.$refs.status.value;
            const picker = this.$refs.datepicker;
            const fromDate = picker.fromDate;
            const toDate = picker.toDate;

            // ✅ NO trailing comma
            this.filter = [
                `'${this.datefilter || 'L'}'`,
                `'${fromDate} 00:00:00.000'`,
                `'${toDate} 23:59:59.000'`,
                `'${this.username || ''}'`,
                `'${this.fullName || ''}'`,
                `'${this.referralCode || ''}'`,
                `'${this.uplineUsername || ''}'`,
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
            this.uplineUsername = '';
            this.status = '';
            this.fromDate = '';
            this.toDate = '';

            this.$refs.datefilter.value = 'L';
            this.$refs.loginUserName.value = '';
            this.$refs.fullName.value = '';
            this.$refs.referralCode.value = '';
            this.$refs.uplineUsername.value = '';
            this.$refs.status.value = '';
            this.$refs.datepicker.reset();
        
            this.parentId = null; 
            this.filter = '';
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        viewdownline(memberId) {
            this.parentId = memberId; // clicked downline
            this.$refs.datatable.refresh();
        },

        viewmemberdownline(memberId) {
            const url = `${this.BASE_URL}/Member/Index/?parentId=${memberId}`;
            window.open(url, '_self'); // use _blank if you want new tab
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
            let adjustmentType = null; 
            const currentUser = this.currentUser;
        
            Swal.fire({
                title: Transfer_Balance,
                html: `
                    <div class-"row">${From} ${currentUser} ${To} ${loginUsername}</div>
                    <input type="text" id="adjustmentInput" class="swal2-input" placeholder="0" inputmode="decimal">
                    <br/>
                    <div class="row">
                        <div class="col-6">
                            <button type="button" id="TransferIn" class="selectable-button form-control" value="+">${TransferIn}</button>
                        </div>
                        <div class="col-6">
                            <button type="button" id="TransferOut" class="selectable-button form-control" value="-">${TransferOut}</button>
                        </div>
                    </div>
                `,
                showCancelButton: true,
                confirmButtonText: Proceed,
                cancelButtonText: Cancel,
                didOpen: () => {
                    document.getElementById('TransferIn').addEventListener('click', () => {
                        adjustmentType = '+';
                        document.getElementById('TransferIn').classList.add('selected');
                        document.getElementById('TransferOut').classList.remove('selected');
                    });
        
                    document.getElementById('TransferOut').addEventListener('click', () => {
                        adjustmentType = '-';
                        document.getElementById('TransferOut').classList.add('selected');
                        document.getElementById('TransferIn').classList.remove('selected');
                    });
        
                    const inputField = document.getElementById('adjustmentInput');
                    inputField.addEventListener('input', (event) => {
                        event.target.value = event.target.value.replace(/[^0-9.]+/, '');
                        const parts = event.target.value.split('.');
                        if (parts.length > 2) {
                            event.target.value = `${parts[0]}.${parts[1]}`;
                        }
                    });
                },
                preConfirm: () => {
                    const adjustmentValue = document.getElementById('adjustmentInput').value;
                    const isValid = /^\d+(\.\d+)?$/.test(adjustmentValue);
                    if (!isValid) {
                        Swal.showValidationMessage(Please_Enter_Valid_Number);
                        return false;
                    }
                    if (!adjustmentType) {
                        Swal.showValidationMessage(Please_Select_Transfer_In_Out);
                        return false;
                    }
        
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
                            //console.log('Transfer confirmed.');

                            axios.post(`${baseUrl}/API/AdjustBalance`, {
                                memberId: memberId,
                                adjustmentValue: adjustmentValue,
                                adjustmentType: adjustmentType
                            }, {
                                headers: {
                                    'Content-Type': 'application/json'
                                }
                            })
                            .then(response => {
                                if (response.data.success) {
                                    Swal.fire({
                                        title: Success,
                                        text: Balance_transfer_successfully,
                                        icon: 'success',
                                        confirmButtonText: Close
                                    }).then(() => {
                                        location.reload();
                                    });
                                } else {
                                    Swal.fire({
                                        title: Error1,
                                        text: `${response.data.message}`,
                                        icon: 'error',
                                        confirmButtonText: Close
                                    }).then(() => {
                                        //location.reload();
                                    });
                                }
                            })
                            .catch(error => {
                                console.error(error);
                                Swal.fire({
                                    title: Error1,
                                    text: Error_Occur ,
                                    icon: 'error',
                                    confirmButtonText: Close
                                }).then(() => {
                                    //location.reload();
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
        }
        
    }
});