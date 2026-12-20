<template>
  <v-menu
    v-model="menu"
    :close-on-content-click="false"
    location="bottom"
    transition="scale-transition"
    min-width="auto"
    :disabled="disabled"
  >
    <template #activator="{ props: menuProps }">
      <v-text-field
        v-model="displayValue"
        :label="label"
        :placeholder="placeholder"
        :variant="variant"
        :density="density"
        :rules="internalRules"
        :disabled="disabled"
        :hide-details="hideDetails"
        inputmode="numeric"
        maxlength="10"
        autocomplete="off"
        clearable
        @update:model-value="onInput"
        @click:clear="onClear"
      >
        <template #prepend-inner>
          <v-icon
            v-bind="menuProps"
            :class="{ 'date-input__picker-icon--disabled': disabled }"
            icon="mdi-calendar"
            style="cursor: pointer"
          ></v-icon>
        </template>
        <template #append-inner>
          <v-icon
            v-bind="menuProps"
            :class="{ 'date-input__picker-icon--disabled': disabled }"
            icon="mdi-calendar-month"
            style="cursor: pointer"
          ></v-icon>
        </template>
      </v-text-field>
    </template>
    <v-date-picker
      v-model="pickerModel"
      color="primary"
      :min="min"
      :max="max"
      @update:model-value="onPickerChange"
    ></v-date-picker>
  </v-menu>
</template>

<script setup>
import { ref, computed, watch } from 'vue'
import {
  DATE_MESSAGES,
  formatDateForApi,
  formatDateForDisplay,
  isValidDateInput,
  maskDateInput,
  toPickerModel,
} from '@/utils/date'

const props = defineProps({
  // Stored/API value: 'dd.MM.yyyy' when apiFormat='dot', 'YYYY-MM-DD' when 'iso'.
  modelValue: { type: [String, Date, Object], default: '' },
  label: { type: String, default: '' },
  placeholder: { type: String, default: 'DD/MM/YYYY' },
  required: { type: Boolean, default: false },
  disabled: { type: Boolean, default: false },
  // Passed to the calendar picker; accepts 'YYYY-MM-DD' strings or Date.
  min: { type: [String, Date], default: undefined },
  max: { type: [String, Date], default: undefined },
  // 'dot' (dd.MM.yyyy, default) or 'iso' (YYYY-MM-DD).
  apiFormat: { type: String, default: 'dot' },
  hideDetails: { type: [Boolean, String], default: 'auto' },
  density: { type: String, default: 'comfortable' },
  variant: { type: String, default: 'outlined' },
  // Extra caller-supplied rules appended after the built-in ones.
  rules: { type: Array, default: () => [] },
})

const emit = defineEmits(['update:modelValue'])

const menu = ref(false)
const pickerModel = ref(null)
const displayValue = ref(formatDateForDisplay(props.modelValue))

const internalRules = computed(() => {
  const base = []
  if (props.required) {
    base.push((v) => (!!v && String(v).trim().length > 0) || DATE_MESSAGES.required)
  }
  base.push((v) => {
    const s = (v ?? '').toString().trim()
    if (!s) return true // emptiness handled by the required rule above
    if (!/^\d{2}\/\d{2}\/\d{4}$/.test(s)) return DATE_MESSAGES.format
    if (!isValidDateInput(s)) return DATE_MESSAGES.invalid
    return true
  })
  return [...base, ...props.rules]
})

function emitModel() {
  const s = (displayValue.value || '').trim()
  if (!s) {
    emit('update:modelValue', '')
    return
  }
  // Only propagate real, valid dates to the parent so payloads never carry
  // partial/garbage values. Validation still surfaces the message to the user.
  emit('update:modelValue', isValidDateInput(s) ? formatDateForApi(s, props.apiFormat) : '')
}

function onInput(raw) {
  const prev = displayValue.value || ''
  let masked = maskDateInput(raw)
  // Support deleting the auto-inserted trailing '/': if the user is removing
  // characters and the mask just re-added a trailing slash, strip it back off.
  if ((raw || '').length < prev.length && masked.endsWith('/') && !(raw || '').endsWith('/')) {
    masked = masked.slice(0, -1)
  }
  displayValue.value = masked
  emitModel()
}

function onClear() {
  displayValue.value = ''
  emit('update:modelValue', '')
}

function onPickerChange(value) {
  displayValue.value = formatDateForDisplay(value)
  emitModel()
  menu.value = false
}

// Keep the calendar in sync with what is currently typed when it opens.
watch(menu, (open) => {
  if (open) pickerModel.value = toPickerModel(displayValue.value)
})

// Reflect external changes (e.g. loading a record for editing) without
// clobbering what the user is actively typing.
watch(
  () => props.modelValue,
  (val) => {
    const currentAsApi = formatDateForApi(displayValue.value, props.apiFormat)
    const incoming = val instanceof Date ? formatDateForApi(formatDateForDisplay(val), props.apiFormat) : (val || '')
    if ((incoming || '') !== (currentAsApi || '')) {
      displayValue.value = formatDateForDisplay(val)
    }
  }
)
</script>

<style scoped>
.date-input__picker-icon--disabled {
  opacity: 0.4;
  pointer-events: none;
}
</style>
