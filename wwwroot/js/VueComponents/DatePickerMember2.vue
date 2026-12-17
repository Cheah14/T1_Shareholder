<template>
    <div class="row" v-cloak>
        <div class="col-1">
            <div class="form-group">
                <label for="FromDate2">{{ datelocalization.fromDate2 }} :</label>
            </div>
        </div>
        <div class="col-2">
            <flat-pickr 
                class="form-control" 
                v-model="fromDate2" 
                :config="{ dateFormat: 'Y-m-d' }">
            </flat-pickr>
        </div> 
      
        <div class="col-1">
            <div class="form-group">
                <label for="ToDate2">{{ datelocalization.toDate2 }} :</label>
            </div>
        </div>
        <div class="col-2">
            <flat-pickr 
                class="form-control" 
                v-model="toDate2" 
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
  
    name: 'DatePicker2',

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
            //default: "",
            default: new Date(Date.now()).toLocaleString().split(', ')[0]
        },
        defaulttodate: {
            type: String,
            default: new Date(Date.now()).toLocaleString().split(', ')[0]
        },
        datelocalization: {
            type: Object,
            default: () => ({})
        }
    },

    data() {
        return {
            fromDate2: moment(new Date()).format(DATE_FORMAT),
            toDate2: moment(new Date()).format(DATE_FORMAT),
        }
    },

    methods: {
        onClick() {
            if(this.fromDate2 == '' || this.toDate2 == '') {
                return Toastr('error', 'Invalid Date Selection, empty selection detected.')
            }
            if(moment(this.fromDate2, 'DD-MM-YYYY').isAfter(moment(this.toDate2, 'DD-MM-YYYY'))) {
                return Toastr('error', 'Invalid Date Selection, from date is bigger than to data')
            }
            const dateObj = {
                'fromDate2': moment(moment(this.fromDate2, 'DD-MM-YYYY')).format('MM-DD-YYYY'),
                'toDate2': moment(moment(this.toDate2, 'DD-MM-YYYY')).format('MM-DD-YYYY')
            };
            this.$emit('refreshtable', dateObj);
        },
        dateChange(value) {
            if (value === '0') // Today
            {
                this.fromDate2 = moment().format(DATE_FORMAT);
                this.toDate2 = moment().format(DATE_FORMAT);
            }
            else if (value === '-1') // Yesterday
            {
                this.fromDate2 = moment().subtract(1, 'days').format(DATE_FORMAT);
                this.toDate2 = moment().subtract(1, 'days').format(DATE_FORMAT);
            }
            else if (value === '7') // This Week
            {
                if (moment().day() === 0) {
                    this.fromDate2 = moment().startOf('week').subtract(6, 'days').format(DATE_FORMAT);
                    this.toDate2 = moment().startOf('week').format(DATE_FORMAT);
                }
                else {
                    this.fromDate2 = moment().startOf('week').add(1, 'days').format(DATE_FORMAT);
                    this.toDate2 = moment().endOf('week').add(1, 'days').format(DATE_FORMAT);
                }
            }
            else if (value === '-7') // Last Week
            {
                if (moment().day() === 0) {
                    this.fromDate2 = moment().startOf('week').subtract(13, 'days').format(DATE_FORMAT);
                    this.toDate2 = moment().startOf('week').subtract(7, 'days').format(DATE_FORMAT);
                }
                else {
                    this.toDate2 = moment().startOf('week').format(DATE_FORMAT);
                    this.fromDate2 = moment().startOf('week').subtract(6, 'days').format(DATE_FORMAT);
                }
            }
            else if (value === '30') // This Month
            {
                this.fromDate2 = moment().startOf('month').format(DATE_FORMAT);
                this.toDate2 = moment().endOf('month').format(DATE_FORMAT);
            }
            else if (value === '-30') // Last Month
            {
                this.fromDate2 = moment().subtract(1, 'months').startOf('month').format(DATE_FORMAT);
                this.toDate2 = moment().subtract(1, 'months').endOf('month').format(DATE_FORMAT);
            }
            else
            {
                Toastr('error', 'Invalid date selection.');
                return false;
            }
            this.$emit('onsearch');
        },
        resetDate(){
            this.fromDate2 = null;
        
        },
        resetDate2(){
            this.toDate2 = null;
        }
    }
}
</script>

<style scoped>
    .form-control{
        background-color: white;
    }
</style>