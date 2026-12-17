<template>
    <div v-cloak>
        <div class="input-group">
            <flat-pickr name="DatePublish"
                class="form-control" 
                v-model="selectDate" 
                :config="flatpickrConfig">
            </flat-pickr> 
            <div class="input-group-prepend">
                <span class="input-group-text">
                    <i class="fa fa-calendar"></i>
                </span>
            </div>
        </div>
    </div>


</template>

<script>
import moment from 'moment';
import flatPickr from 'vue-flatpickr-component';
import 'flatpickr/dist/flatpickr.css';
import { DATE_FORMAT, DATE_FORMAT_TIME } from '../../js/helpers/const';
export default {
  
    name: 'DateSelecterMessage',

    components : {
        'flat-pickr': flatPickr
    },

    mounted() {
        if (this.defaultselectdate !== '') {
            this.selectDate = moment(this.defaultselectdate, 'DD/MM/YYYY HH:mm:ss').format('YYYY-MM-DD HH:mm:ss');
        } 
        else {
            this.selectDate = moment(new Date()).format(DATE_FORMAT);
        }
    },

    props: {
        dateformat: {
            type: String,
            default: 'Y-m-d H:i:S'
        },
        defaultselectdate: {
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
            selectDate: moment(new Date()).format(DATE_FORMAT_TIME),
            flatpickrConfig: {
                dateFormat: this.dateformat,
                enableTime: true,
                noCalendar: false,
                time_24hr: true
            }
        }
    },

    methods: {
            onClick() {
            if(this.selectDate == '') {
                return Alert('error', 'Invalid Date Selection, empty selection detected.')
            }  
        },
    }
}

</script>

<style scoped>
    .form-control{
        background-color: white;
    }
</style>