<template>
    <div class="row" v-cloak>
        <div class="col-1">
            <div class="form-group">
                <label for="FromDate">{{ datelocalization.fromDate }}:</label>
            </div>
        </div>
        <div class="col-2">
            <flat-pickr 
                    class="form-control" 
                    v-model="fromDate" 
                    :config="{ dateFormat: 'Y-m-d' }">
            </flat-pickr>
        </div> 
        <div class="col-1">
            <div class="form-group">
                <label for="ToDate">{{ datelocalization.toDate }}:</label>
            </div>
        </div>
        <div class="col-2">
            <flat-pickr 
                    class="form-control" 
                    v-model="toDate" 
                    :config="{ dateFormat: 'Y-m-d' }">
            </flat-pickr>
        </div>
    </div>
</template>

<script>
import moment from 'moment';
import flatPickr from 'vue-flatpickr-component';
import 'flatpickr/dist/flatpickr.css';
import { DATE_FORMAT } from '../helpers/const';

export default {

    name: 'DatePicker',

    components : {
        'flat-pickr': flatPickr
    },

    props: {
        dateformat: {
            type: String,
            default: 'd-m-Y'
        },
        defaultfromdate: {
            type: String,
            default: null,
        },
        defaulttodate: {
            type: String,
            default: null,
        },
        datelocalization: {
            type: Object,
            default: () => ({})
        }
    },

    data() {
        return {
            fromDate: null,
            toDate: null,
        }
    },

    methods: {
        onClick() {
            if(this.fromDate == '' || this.toDate == '') {
                return Toastr('error', 'Invalid Date Selection, empty selection detected.')
            }
            if(moment(this.fromDate, 'DD-MM-YYYY').isAfter(moment(this.toDate, 'DD-MM-YYYY'))) {
                return Toastr('error', 'Invalid Date Selection, from date is bigger than to data')
            }
            const dateObj = {
                'fromDate': moment(moment(this.fromDate, 'DD-MM-YYYY')).format('MM-DD-YYYY'),
                'toDate': moment(moment(this.toDate, 'DD-MM-YYYY')).format('MM-DD-YYYY')
            };
            this.$emit('refreshtable', dateObj);
        },
        dateChange(value) {
            if (value === '0') // Today
            {
                this.fromDate = moment().format(DATE_FORMAT);
                this.toDate = moment().format(DATE_FORMAT);
            }
            else if (value === '-1') // Yesterday
            {
                this.fromDate = moment().subtract(1, 'days').format(DATE_FORMAT);
                this.toDate = moment().subtract(1, 'days').format(DATE_FORMAT);
            }
            else if (value === '7') // This Week
            {
                if (moment().day() === 0) {
                    this.fromDate = moment().startOf('week').subtract(6, 'days').format(DATE_FORMAT);
                    this.toDate = moment().startOf('week').format(DATE_FORMAT);
                }
                else {
                    this.fromDate = moment().startOf('week').add(1, 'days').format(DATE_FORMAT);
                    this.toDate = moment().endOf('week').add(1, 'days').format(DATE_FORMAT);
                }
            }
            else if (value === '-7') // Last Week
            {
                if (moment().day() === 0) {
                    this.fromDate = moment().startOf('week').subtract(13, 'days').format(DATE_FORMAT);
                    this.toDate = moment().startOf('week').subtract(7, 'days').format(DATE_FORMAT);
                }
                else {
                    this.toDate = moment().startOf('week').format(DATE_FORMAT);
                    this.fromDate = moment().startOf('week').subtract(6, 'days').format(DATE_FORMAT);
                }
            }
            else if (value === '30') // This Month
            {
                this.fromDate = moment().startOf('month').format(DATE_FORMAT);
                this.toDate = moment().endOf('month').format(DATE_FORMAT);
            }
            else if (value === '-30') // Last Month
            {
                this.fromDate = moment().subtract(1, 'months').startOf('month').format(DATE_FORMAT);
                this.toDate = moment().subtract(1, 'months').endOf('month').format(DATE_FORMAT);
            }
            else
            {
                Toastr('error', 'Invalid date selection.');
                return false;
            }
            this.$emit('onsearch'); 
        },
        resetDate(){
            this.fromDate = null;
        
        },
        resetDate2(){
            this.toDate = null;
        },
    }
}
</script>

<style scoped>
    .form-control{
        background-color: white;
    }
</style>