<template>
  <div v-cloak class="date-range-row">
    <!-- FROM -->
    <div class="input-group date-item" data-wrap="true">
      <flat-pickr
        class="form-control"
        v-model="fromDate"
        :config="pickerConfig"
        data-input
      />
      <div class="input-group-prepend maxheight">
        <button
          class="btn btn-default"
          type="button"
          data-toggle
        >
          <i class="fa fa-calendar"></i>
        </button>
      </div>
    </div>

    <!-- TO -->
    <div class="input-group date-item" data-wrap="true">
      <flat-pickr
        class="form-control"
        v-model="toDate"
        :config="pickerConfig"
        data-input
      />
      <div class="input-group-prepend maxheight">
        <button
          class="btn btn-default"
          type="button"
          data-toggle
        >
          <i class="fa fa-calendar"></i>
        </button>
      </div>
    </div>
  </div>
</template>



<script>
import moment from 'moment'
import flatPickr from 'vue-flatpickr-component'
import 'flatpickr/dist/flatpickr.css'
import { DATE_FORMAT } from '../helpers/const'

export default {
  name: 'DatePickerCombine',

  components: {
    'flat-pickr': flatPickr
  },

  props: {
    defaultFromDate: {
      type: String,
      default: null
    },
    defaultToDate: {
      type: String,
      default: null
    }
  },

  data() {
    return {
      fromDate: null,
      toDate: null,
      pickerConfig: {
        dateFormat: 'Y-m-d',
        wrap: true
      }
    }
  },

  mounted() {
    this.fromDate = this.defaultFromDate
    this.toDate = this.defaultToDate
  },

  methods: {
    validateDates() {
      if (!this.fromDate || !this.toDate) {
        Toastr('error', 'Invalid Date Selection, empty selection detected.')
        return false
      }

      if (moment(this.fromDate).isAfter(moment(this.toDate))) {
        Toastr('error', 'From date cannot be later than To date')
        return false
      }

      return true
    },

    emitSearch() {
      if (!this.validateDates()) return

      this.$emit('refreshtable', {
        fromDate: moment(this.fromDate).format('MM-DD-YYYY'),
        toDate: moment(this.toDate).format('MM-DD-YYYY')
      })
    },

    dateChange(value) {
      switch (value) {
        case '0': // Today
          this.fromDate = moment().format(DATE_FORMAT)
          this.toDate = moment().format(DATE_FORMAT)
          break

        case '-1': // Yesterday
          this.fromDate = moment().subtract(1, 'days').format(DATE_FORMAT)
          this.toDate = moment().subtract(1, 'days').format(DATE_FORMAT)
          break

        case '7': // This Week
          this.fromDate = moment().startOf('week').add(1, 'days').format(DATE_FORMAT)
          this.toDate = moment().endOf('week').add(1, 'days').format(DATE_FORMAT)
          break

        case '-7': // Last Week
          this.fromDate = moment().startOf('week').subtract(6, 'days').format(DATE_FORMAT)
          this.toDate = moment().startOf('week').format(DATE_FORMAT)
          break

        case '30': // This Month
          this.fromDate = moment().startOf('month').format(DATE_FORMAT)
          this.toDate = moment().endOf('month').format(DATE_FORMAT)
          break

        case '-30': // Last Month
          this.fromDate = moment().subtract(1, 'month').startOf('month').format(DATE_FORMAT)
          this.toDate = moment().subtract(1, 'month').endOf('month').format(DATE_FORMAT)
          break

        default:
          Toastr('error', 'Invalid date selection.')
          return
      }

      this.emitSearch()
    },

    reset() {
      this.fromDate = null
      this.toDate = null
    },

    setDates(from, to) {
      this.fromDate = from
      this.toDate = to
    }
  }
}
</script>

<style scoped>
.date-range-row {
  display: flex;
  align-items: center;
  width: 100%;
  max-width: 400px; /* optional */
}
.form-control {
  background-color: white;
}
.date-field {
  height: 38px;
  border-radius: 0;
  border: 1px solid #ced4da;
}

.date-field.from {
  border-top-left-radius: 4px;
  border-bottom-left-radius: 4px;
  border-right: none; /* remove inner border */
}

.date-field.to {
  border-top-right-radius: 4px;
  border-bottom-right-radius: 4px;
}

</style>

