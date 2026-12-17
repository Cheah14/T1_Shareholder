import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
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
    },

    components: {
        'clip-loader': ClipLoader,
        'currencytable': Currencytable,
        'dialog2': Dialog2,
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        memberlist: {},
        memberId:"",
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_ReferralList',
        sortColumn: 'MemberId',
        filter: '',
        columnName: 'MemberId,LoginUsername,DirectUpline,ReferralCode,ReferralRankName,Class1MemberCnt,Class1ActiveCnt,Class2MemberCnt,Class3MemberCnt,Rebate',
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
        comColumns(is_action = false, hiddenColumn = '') {
            let columnNameArr = this.columnName.split(',');
            if (is_action) {
                columnNameArr.push('Actions');
            }
            if (hiddenColumn === 'MemberId') {
                const memberIndex = columnNameArr.indexOf('MemberId');
                if (memberIndex !== -1) {
                    columnNameArr.splice(memberIndex, 1); 
                }
            }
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
            })
            .catch(error => {
                this.isLoading = false;
                console.log(error)
            })
        },
        redirectToEditPage(memberId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/ReferralList/MemberIndex/' + memberId, '_blank');
            this.isLoading = false;
        },
        redirectToEditPage2(memberId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/ReferralList/TeamReport/' + memberId, '_blank');
            this.isLoading = false;
        },
        onSearch() {
            this.isLoading = true;
            this.filter = "";
            this.loginUserName = this.$refs.loginUserName.value;
            this.directUpline = this.$refs.directUpline.value;
            this.referralCode = this.$refs.referralCode.value;
            this.referralRank = this.$refs.referralRank.value;

            if(this.loginUserName) {
                this.filter += ` AND [LoginUsername] LIKE '%${this.loginUsername}%'`;
            }
            if(this.directUpline) {
                this.filter +=  ` AND [DirectUpline]='${this.directUpline}'`;
            }
            if(this.referralCode) {
                this.filter +=  ` AND [ReferralCode]='${this.referralCode}'`;
            }
            if(this.referralRank) {
                this.filter +=  ` AND [ReferralRank]='${this.referralRank}'`;
            }

            this.isLoading = false;
            this.$refs.datatable.refresh();   
        },
        resetFilters() {
            this.isLoading = true;
            this.loginUserName = '';
            this.directUpline = '';
            this.referralCode = '';
            this.referralRank = '';

            this.$refs.loginUserName.value = '';
            this.$refs.directUpline.value = '';
            this.$refs.referralCode.value = '';
            this.$refs.referralRank.value = '';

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
        removeRebate(Rebate) {
            return Rebate.replace(/\.?0+$/, '');
        },
        redirectToMemberList(memberId) {
            console.log(memberId);
            this.isLoading = true;
            window.location.href = this.BASE_URL + '/ReferralList/MemberIndex/' + memberId;
        },   
        redirectToTeamReport(memberId) {
            this.isLoading = true;
            window.location.href = this.BASE_URL + '/ReferralList/TeamReport/' + memberId;
        },       
    }
});