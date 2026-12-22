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
        variant="outlined"
        density="comfortable"
        hide-details="auto"
        v-bind="$attrs"
        :model-value="displayValue"
        :rules="rules"
        :disabled="disabled"
        placeholder="DD/MM/YYYY"
        inputmode="numeric"
        maxlength="10"
        autocomplete="off"
        clearable
        @update:model-value="onInput"
      >
        <template #prepend-inner>
          <v-icon v-bind="menuProps" icon="mdi-calendar"></v-icon>
        </template>
      </v-text-field>
    </template>
    <v-date-picker v-model="pickerModel" color="primary" @update:model-value="onPickerChange"></v-date-picker>
  </v-menu>
</template>

<script setup>
import { ref, watch } from 'vue'
import { DATE_MESSAGES, formatDateForApi, formatDateForDisplay, maskDateInput, parseDateInput } from '@/utils/date'

defineOptions({ inheritAttrs: false })

const props = defineProps({
  modelValue: { type: String, default: '' },
  apiFormat: { type: String, default: 'dot' }, // 'dot' = dd.MM.yyyy, 'iso' = YYYY-MM-DD
  required: { type: Boolean, default: false },
  disabled: { type: Boolean, default: false },
})
const emit = defineEmits(['update:modelValue'])

const menu = ref(false)
const pickerModel = ref(null)
const displayValue = ref(formatDateForDisplay(props.modelValue))

const rules = [
  (v) => !!v || !props.required || DATE_MESSAGES.required,
  (v) => !v || v.length === 10 || DATE_MESSAGES.format,
  (v) => !v || !!parseDateInput(v) || DATE_MESSAGES.invalid,
]

function setDisplay(value) {
  displayValue.value = value
  // Partial or invalid dates count as empty; emit only real changes so filters do not reload on every digit.
  const next = formatDateForApi(value, props.apiFormat)
  if (next !== (props.modelValue || '')) emit('update:modelValue', next)
}

function onInput(raw) {
  let masked = maskDateInput(raw)
  // Let backspace remove the slash that the mask adds
  if ((raw || '').length < displayValue.value.length && masked.endsWith('/') && !raw?.endsWith('/')) {
    masked = masked.slice(0, -1)
  }
  setDisplay(masked)
}

function onPickerChange(value) {
  setDisplay(formatDateForDisplay(value))
  menu.value = false
}

watch(menu, (open) => {
  const d = open && parseDateInput(displayValue.value)
  if (open) pickerModel.value = d ? new Date(d.year, d.month - 1, d.day) : null
})

watch(() => props.modelValue, (value) => {
  if ((value || '') !== formatDateForApi(displayValue.value, props.apiFormat)) displayValue.value = formatDateForDisplay(value)
})
</script>
