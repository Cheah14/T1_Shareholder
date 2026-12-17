<template>
  <div v-cloak class="d-flex gap-2">
    <!-- From Date -->
    <div class="input-group">
      <flat-pickr 
        :name="fromName"
        class="form-control"
        v-model="fromDate"
        :config="flatpickrConfig"
      ></flat-pickr>
      <div class="input-group-prepend maxheight">
        <button class="btn btn-default" type="button" title="Toggle" data-toggle>
          <i class="fa fa-calendar"></i>
        </button>
      </div>
    </div>

    <!-- To Date -->
    <div class="input-group">
      <flat-pickr 
        :name="toName"
        class="form-control"
        v-model="toDate"
        :config="flatpickrConfig"
      ></flat-pickr>
      <div class="input-group-prepend maxheight">
        <button class="btn btn-default" type="button" title="Toggle" data-toggle>
          <i class="fa fa-calendar"></i>
        </button>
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
  name: 'DateRangePicker',

  components: {
    'flat-pickr': flatPickr
  },

  mounted() {
    var selectedLanguage = document.getElementById("requestCulture_RequestCulture_UICulture_Name").value;

    if (this.defaultfromdate) {
      this.fromDate = moment(this.defaultfromdate).format(DATE_FORMAT);
    } else {
      this.fromDate = moment(new Date()).format(DATE_FORMAT);
    }

    if (this.defaulttodate) {
      this.toDate = moment(this.defaulttodate).format(DATE_FORMAT);
    } else {
      this.toDate = moment(new Date()).format(DATE_FORMAT);
    }
  },

  props: {
    fromName: { type: String, default: 'ValidBegin' },
    toName: { type: String, default: 'ValidEnd' },
    defaultfromdate: { type: String, default: '' },
    defaulttodate: { type: String, default: '' },
    dateformat: { type: String, default: 'Y-m-d' },
    datelocalization: { type: Object, default: () => ({}) }
  },

  data() {
    return {
      fromDate: '',
      toDate: '',
      flatpickrConfig: {
        dateFormat: this.dateformat,
        enableTime: false,
        noCalendar: false,
        wrap: true,
        time_24hr: true,
      }
    };
  },

  methods: {
    resetFromDate() { this.fromDate = ''; },
    resetToDate() { this.toDate = ''; },
    getDates() { return { fromDate: this.fromDate, toDate: this.toDate }; }
  }
};
</script>

<style scoped>
.form-control {
  background-color: white;
}
.maxheight {
  max-height: 32px;
}
.d-flex.gap-2 > * { flex: 1; }
</style>
