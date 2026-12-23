// The API stores these values in English; only the shown text is Albanian.
export const vehicleTypeItems = [
  { title: 'Manual', value: 'Manual' },
  { title: 'Automatik', value: 'Automatic' },
]
export const paymentMethodItems = [
  { title: 'Bankë', value: 'Bank' },
  { title: 'Para në dorë', value: 'Cash' },
]
const paymentTypes = {
  'Registration Installment': 'Kësti i regjistrimit',
  'Document Withdrawal': 'Tërheqja e dokumentëve',
  'Driving Payment': 'Pagesa e vozitjes',
  'Driving Session': 'Vozitje',
}

const labelOf = (items, value) => items.find((i) => i.value === value)?.title ?? value ?? ''
export const vehicleTypeLabel = (value) => labelOf(vehicleTypeItems, value)
export const paymentMethodLabel = (value) => labelOf(paymentMethodItems, value)
export const paymentTypeLabel = (value) => paymentTypes[value] ?? value
