import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';
import { isObjectEmpty } from '../../helpers/utils';
import ClipLoader from '../../VueComponents/Loading.vue';
import DatePickerFromDate from '../../VueComponents/DatePickerFromDate.vue';
import DatePickerToDate from '../../VueComponents/DatePickerToDate.vue';
import Currencytable from '../../VueComponents/Currencytable';
import Dialog2 from '../../VueComponents/Dialog2';
import DatePickerCombine from '../../VueComponents/DatePickerCombine';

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
        'date-picker-from-date': DatePickerFromDate,
        'date-picker-to-date': DatePickerToDate,
        'currencytable': Currencytable,
        'dialog2': Dialog2,
        'date-picker-combine': DatePickerCombine,
    },

    data: {
        memberlist: [],
        memberId:'',
        memberlist: {},
        BASE_URL: baseUrl,
        isLoading: false,
        //content:'@Model.Content',
        // VueServerTable Property Start Here
        vwName: 'vwBO_CampaignContributor',
        sortColumn: 'CContributorId',
        filter: '',
        columnName: 'CContributorId,CampaignId,CampaignName,ActivityName,DateJoin,DateExpiry,Username,CurrencyName,TurnoverLimit,TransferIn,TransferOut,BonusIn,GameStake,GameValid,GameTurnover,GamePayout,GameProfit,Status,StatusDescr',
        //Content0,
        options: {
            headings: headings,
            sortable: ['CContributorId'],
            filterable: [],
            texts: {
                count: localizedText1,
                noResults: localizedText21,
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
                    ascending: this.orderBy['descending'] ? 1 : 0,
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
            },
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
        handleSelectChange(selectedValue) {
            if (this.$refs.datatable) {
                this.$refs.datatable.setLimit(parseInt(selectedValue));
            }
        },
        onSearch() {
            this.isLoading = true;
            this.filter = "";

            const picker = this.$refs.datepicker;
            const fromDate = picker.fromDate;
            const toDate = picker.toDate;

            this.username = this.$refs.username.value;
            this.status = this.$refs.status.value;
            this.campaignname = this.$refs.campaignname.value;
            this.activityname = this.$refs.activityname.value;

            if (fromDate && toDate) {
                this.filter = `[DateJoin]>='${fromDate} 00:00:00.000' 
                                AND [DateJoin]<='${toDate} 23:59:59.000'`;
            }

            if (this.username) {
                this.filter += ` AND [Username]='${this.username}'`;
            }
            if (this.status) {
                this.filter += ` AND [Status] LIKE '%${this.status}%'`;
            }
            if (this.campaignname) {
                this.filter += ` AND [CampaignName]='${this.campaignname}'`;
            }
            if (this.activityname) {
                this.filter += ` AND [ActivityName]='${this.activityname}'`;
            }

            this.isLoading = false;
            this.$refs.datatable.refresh();
        },


        resetFilters() {
            this.isLoading = true;

            this.username = '';
            this.status = '';
            this.campaignname = '';
            this.activityname = '';

            this.$refs.username.value = '';
            this.$refs.status.value = '';
            this.$refs.campaignname.value = '';
            this.$refs.activityname.value = '';

            this.$refs.datepicker.reset();

            this.filter = '';
            this.isLoading = false;
            this.$refs.datatable.refresh();
        },

        getStatusColor(IsActive) {
            if (IsActive == true) {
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
        // redirectToInsertPage() {
        //     this.isLoading = true;
        //     window.open(this.BASE_URL + '/Promotion/Insert/', '_blank');
        //     this.isLoading = false;
        // },
        // redirectToEditPage(MessageId) {
        //     this.isLoading = true;
        //     window.open(this.BASE_URL + '/Promotion/Edit/' + MessageId, '_blank');
        //     this.isLoading = false;
        // }, 
        // decodeContent(encodedContent) {
        //     return he.decode(he.decode(encodedContent || ''));
        // },
        decodeContent1(encodedContent) {
            console.log('Raw JSON Data:', encodedContent);           
            try {
                return he.decode(encodedContent || '', { isAttributeValue: false });
            } catch (error) {
                console.error('Error decoding HTML entities:', error);
                return encodedContent || '';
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
        saveChange(cContributorId) {
            Swal.fire({
                title: localizedTitle,
                // text: localizedText2,
                icon: 'question',
                showCancelButton: true,
                confirmButtonText: localizedTSubmit,
                cancelButtonText: localizedTCancel,
                confirmButtonColor: '#28A745',
                cancelButtonColor: '#d33',
                allowOutsideClick: false
            }).then((result) => {
                if (result.isConfirmed) {
                    axios.post(`${baseUrl}/CampaignContributor/Edit`, {
                        CContributorId: parseInt(cContributorId),
                    })
                    .then(response => {
                        console.log('API response received:', response);

                        // ✅ Check success from API response
                        if (response.data.success) {
                            Swal.fire({
                                icon: 'success',
                                title: Success,
                                text: response.data.message || 'Updated successfully'
                            }).then(() => {
                                location.reload();
                            });
                        } else {
                            Swal.fire({
                                icon: 'error',
                                title: Error_Occur,
                                text: response.data.message || 'Update failed'
                            });
                        }
                    })
                    .catch(error => {
                        Swal.fire({
                            icon: 'error',
                            title: Error_Occur,
                            text: Error_Occur
                        });
                        console.error('API error:', error);
                    });
                }
            });
        }


        // saveChange(cContributorId, status) {
        //     //console.log('Saving changes for', gCategoryId, status);
            
        //     axios.post(`${baseUrl}/CampaignContributor/Edit`, {
        //         CContributorId: parseInt(cContributorId),          
        //         Status: status     
        //     }, {
        //         headers: {
        //             'Content-Type': 'application/json'
        //         }
        //     })
        //     .then(response => {
        //         if (response.data.success) {
        //             location.reload();
        //         }
        //         else 
        //         {
        //             location.reload();
        //         }
        //     })
        //     .catch(error => {
        //         console.error("Error saving:", error);
        //     });
        // }
        
    },

    computed: {
        decodedData() {
            const doubleDecodedContent = this.decodeContent(this.content);
            return [{ content: doubleDecodedContent }]; 
        }
    },
   
});