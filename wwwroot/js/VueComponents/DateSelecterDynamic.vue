<template>
    <div v-cloak>
        <div class="input-group">
            <flat-pickr 
                :name= "name"
                class="form-control" 
                v-model="selectDate" 
                :config="flatpickrConfig"
            >
            </flat-pickr> 
            <div class="input-group-prepend maxheight">
                <button class="btn btn-default" type="button" title="Toggle" data-toggle>
                    <i class="fa fa-calendar"></i>
                    <span aria-hidden="true" class="sr-only"></span>
                </button>
            </div>
        </div>
    </div>
</template>

<script>
import moment from 'moment';
import flatPickr from 'vue-flatpickr-component';
import 'flatpickr/dist/flatpickr.css';
import { DATE_FORMAT, DATE_FORMAT_TIME } from '../helpers/const';

export default {
    name: 'DateSelecterDynamic',

    components: {
        'flat-pickr': flatPickr
    },

    mounted() {
        var selectedLanguage = document.getElementById("requestCulture_RequestCulture_UICulture_Name").value;
        if (this.defaultselectdate !== '' && selectedLanguage == "en-GB") {
            this.selectDate = moment(this.defaultselectdate, 'DD/MM/YYYY HH:mm:ss').format('YYYY-MM-DD HH:mm:ss');
        } 
        else if (this.defaultselectdate !== '' && selectedLanguage == "zh-CN") {
            let parsedDate = moment(this.defaultselectdate, 'YYYY/M/D A h:mm:ss');
            if (this.defaultselectdate.includes('下午') && parsedDate.hours() != 12) {
                parsedDate.add(12, 'hours');
            }
            if (this.defaultselectdate.includes('上午') && parsedDate.hours() == 12) {
                parsedDate.hours(0);
            }
            this.selectDate = parsedDate.format('YYYY-MM-DD HH:mm:ss');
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
            default: ''
        },
        datelocalization: {
            type: Object,
            default: () => ({})
        },
        name: {
            type: String,
        },
    },

    data() {
        return {
            selectDate: moment(new Date()).format(DATE_FORMAT_TIME),
            flatpickrConfig: {
                dateFormat: this.dateformat,
                enableTime: true,
                noCalendar: false,
                time_24hr: true,
                wrap: true,
            }
        };
    },

    methods: {
        onClick() {
            if (this.selectDate === '') {
                return Alert('error', 'Invalid Date Selection, empty selection detected.');
            }
        },
    }
};
</script>

<style scoped>
    .form-control{
        background-color: white;
    }
    .maxheight {
        max-height: 32px;
    }
</style>