<template>
    <div class="row" v-cloak>
        <div class="col-2">
            <div class="form-group">
                <label for="SelectDate">{{ datelocalization.selectDate }} :</label>
            </div>
        </div>
        <div class="col-3">
            <div class="form-group">
                <flat-pickr name="DateOfBirth"
                    class="form-control" 
                    v-model="selectDate" 
                    :config="{ dateFormat: 'Y-m-d' }">
                </flat-pickr>
            </div>
        </div>
    </div>
</template>

<script>
import moment from 'moment';
import flatPickr from 'vue-flatpickr-component';
import 'flatpickr/dist/flatpickr.css';
import { DATE_FORMAT } from '../helpers/const';
export default {
  
    name: 'DateSelecterMember',

    components : {
        'flat-pickr': flatPickr
    },

    mounted() {
        if (this.defaultselectdate != '') {
            this.selectDate = moment(this.defaultselectdate, "DD/MM/YYYY HH:mm:ss").format("YYYY-MM-DD");
        }
    },

    props: {
        dateformat: {
            type: String,
            default: 'd-m-Y'
        },
        defaultselectdate: {
            type: String,
            default: ''
        },
        datelocalization: {
            type: Object,
            default: () => ({})
        }
    },
    data() {
        return {
            selectDate: moment(new Date()).format(DATE_FORMAT),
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