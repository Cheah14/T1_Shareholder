<template>
    <v-server-table :columns="columns" :options="options" ref="datatable">
        <template slot="Actions" slot-scope="{ row }">
            <a :href="row.ReferralRank">
                Edit
            </a>
        </template>
    </v-server-table>
</template>

<script>
import { ServerTable } from 'vue-tables-2';
import axios from 'axios';
import VueAxios from 'vue-axios';

Vue.use(ServerTable);
Vue.use(VueAxios, axios);


const headings = {
    "ReferralRank": "ReferralRank",
    "Name": "Name",
    "Descr": "Descr", 
    "Req_ReferralCnt": "Req_ReferralCnt",
    "Req_DownlineCnt": "Req_DownlineCnt",
    "Req_ActiveAccountOnly": "Req_ActiveAccountOnly",
    "Priority": "Priority",
    "IsActive": "IsActive",
    "Actions": "Actions"
};

export default {
    name: 'VueServerTable',

    props: {
        params:{
            type: Array,
            default: () => {}
        },
        columns:{
            type: Array,
            default: () => {}
        },
        filters:{
            type: String,
            default: ''
        },
        sortcolumn:{
            type: String,
            default: ''
        },
        vwname:{
            type: String,
            default: ''
        },
        isaction :{
            type: Boolean,
            default: false
        }
    },

    data() {
        return {
            options: {
                headings: headings,
                sortable: [],
                filterable: [],
                customFilters: [],
                requestFunction: function (data) {
                    const params = {
                        table_name: this.$parent.vwname,
                        column_name: this.$parent.columns.slice(0, 2).join(',') + ',' + this.$parent.columns.slice(2).join(','),
                        custom_filter: this.$parent.filters,
                        sort_column: (this.$parent.sortcolumn == '') ? this.$parent.columns[0] : this.$parent.sortcolumn,
                        page: this.page,
                        limit: this.limit,
                        orderBy: this.orderBy['column'] ? this.orderBy['column'] : this.$parent.columns[0],
                        ascending: this.orderBy['ascending'] ? 1 : 0,
                        customQueries: this.customQueries
                    };
                    return this.axios.get(`${baseUrl}/Api/SearchList/`, {
                        params: params
                    }).catch(function (e) {
                        this.dispatch('error', e);
                    }.bind(this));
                },
                responseAdapter: function(resp) {
                    const data = JSON.parse(resp.data.data);
                    return {
                        data: data,
                        count: resp.data.count
                    }
                }
            }
        }
    },
    
    mounted() {
    },

    methods: {
        headingComputed() {
            let headings = {
                "ReferralRank": "ReferralRank",
                "Name": "Name",
                "Descr": "Descr", 
                "Req_ReferralCnt": "Req_ReferralCnt",
                "Req_DownlineCnt": "Req_DownlineCnt",
                "Req_ActiveAccountOnly": "Req_ActiveAccountOnly",
                "Priority": "Priority",
                "IsActive": "IsActive",
                "Action": "Action"
            }
            return headings;
        },
        onSearch() {
            console.log('hi');
        },
    }
}
</script>

<style scoped>
</style>