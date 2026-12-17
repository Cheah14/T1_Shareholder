import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import swal from 'sweetalert';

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
    },

    data: {
        BASE_URL: baseUrl,
        isLoading: false,
        bankId:"",
        // VueServerTable Property Start Here
        vwName: 'vwBOffice_BankManagement',
        sortColumn: 'BankId',
        filter: '',
        columnName: 'BankId,CurrencyName,BankName,BankAccNo,Descr,BankAccHolder,MINWithdrawal,MAXWithdrawal,MINDeposit,MAXDeposit,IsActive',
        options: {
            headings: headings,
            sortable: ['BankId'],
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
                //console.log(resp.data.data);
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
        getStatusColor(IsActive) {
            if (IsActive === 'True') {
                return 'green';
            } else {
                return 'red';
            }
        },
        getStatusText(IsActive) {
            if (IsActive === 'True') {
                return 'Active';
            } else {
                return 'Inactive';
            }
        },
        redirectToEditPage(BankId) {
            this.isLoading = true;
            window.open(this.BASE_URL + '/BankManagement/Edit/' + BankId, '_blank');
            this.isLoading = false;
        },
        onSearch() {
            this.isLoading = true;
            this.filter = "";
            this.currency = this.$refs.currency.value;
            this.bankName = this.$refs.bankName.value;
            this.bankAccNo = this.$refs.bankAccNo.value;
            this.bankAccHolder = this.$refs.bankAccHolder.value;
            this.isActive = this.$refs.isActive.value;

            if(this.currency) {
                this.filter +=  ` AND [CurrencyName]='${this.currency}'`;
            }
            if(this.bankName) {
                this.filter += ` AND [BankName] LIKE '%${this.bankName}%'`;
            }
            if(this.bankAccNo) {
                this.filter +=  ` AND [BankAccNo]='${this.bankAccNo}'`;
            }
            if(this.bankAccHolder) {
                this.filter +=  ` AND [BankAccHolder]='${this.bankAccHolder}'`;
            }
            if(this.isActive) {
                this.filter +=  ` AND [IsActive]='${this.isActive}'`;
            }

            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        resetFilters() {
            this.isLoading = true;
            this.currency = '';
            this.bankName = '';
            this.bankAccNo = '';
            this.bankAccHolder = '';
            this.isActive = '';
    
            this.$refs.currency.value = '';
            this.$refs.bankName.value = '';
            this.$refs.bankAccNo.value = '';
            this.$refs.bankAccHolder.value = '';
            this.$refs.isActive.value = '';
            
            this.filter = '';
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },
        onDelete(BankId) {
            swal({
                title: localizedTitle,
                text: localizedText4,
                icon: 'warning',
                buttons: true,
                dangerMode: true,
            }).then((willdelete) => {
                if (willdelete) {
                    //console.log(BankId)
                    axios.delete(`/BankManagement/Index/${BankId}`)
                    .then((response) => {
                        console.log(BankId)
                        if (response.data.success) {
                        //console.log(BankId)
                        //console.log(response.data)
                            window.location.reload();
                        } else {
                            swal(localizedError);
                        }
                    })
                    .catch((error) => {
                        swal(localizedError);
                    });
                }
            });
        },
        removeMINWithdrawal(MINWithdrawal) {
            return MINWithdrawal.replace(/\.?0+$/, '');
        },
        removeMAXWithdrawal(MAXWithdrawal) {
            return MAXWithdrawal.replace(/\.?0+$/, '');
        },
        removeMINDeposit(MINDeposit) {
            return MINDeposit.replace(/\.?0+$/, '');
        },
        removeMAXDeposit(MAXDeposit) {
            return MAXDeposit.replace(/\.?0+$/, '');
        },
    }
});