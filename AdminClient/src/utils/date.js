// Dates are shown and typed as DD/MM/YYYY.
// The API gets 'dot' (dd.MM.yyyy, the nvarchar date columns) or 'iso' (YYYY-MM-DD).
// Conversions are string based, so date-only values never shift with the time zone.

export const DATE_MESSAGES = {
  format: 'Ju lutem shkruani datën në formatin DD/MM/YYYY.',
  invalid: 'Data e vendosur nuk është valide.',
  required: 'E detyrueshme',
}

const pad2 = (value) => String(value).padStart(2, '0')

// 'DD/MM/YYYY' -> { day, month, year }, or null when it is not a real calendar date
export function parseDateInput(str) {
  const match = /^(\d{2})\/(\d{2})\/(\d{4})$/.exec(String(str ?? '').trim())
  if (!match) return null
  const [day, month, year] = match.slice(1).map(Number)
  if (month < 1 || month > 12 || year < 1000) return null
  if (day < 1 || day > new Date(year, month, 0).getDate()) return null
  return { day, month, year }
}

export function formatDateForApi(str, format = 'dot') {
  const parsed = parseDateInput(str)
  if (!parsed) return ''
  const { day, month, year } = parsed
  return format === 'iso' ? `${year}-${pad2(month)}-${pad2(day)}` : `${pad2(day)}.${pad2(month)}.${year}`
}

// Accepts Date, dd.MM.yyyy, DD/MM/YYYY, YYYY-MM-DD and ISO datetimes; anything else is returned as is
export function formatDateForDisplay(value) {
  if (!value) return ''
  if (value instanceof Date) {
    return Number.isNaN(value.getTime()) ? '' : `${pad2(value.getDate())}/${pad2(value.getMonth() + 1)}/${value.getFullYear()}`
  }
  const str = String(value).trim()
  let m = /^(\d{1,2})[./-](\d{1,2})[./-](\d{4})$/.exec(str)
  if (m) return `${pad2(m[1])}/${pad2(m[2])}/${m[3]}`
  m = /^(\d{4})-(\d{2})-(\d{2})/.exec(str)
  return m ? `${m[3]}/${m[2]}/${m[1]}` : str
}

export const formatDateTimeForDisplay = (date) =>
  date ? `${formatDateForDisplay(date)} ${pad2(date.getHours())}:${pad2(date.getMinutes())}` : ''

// Keeps digits and inserts the slashes while typing: 2512 -> 25/12/
export function maskDateInput(raw) {
  const digits = String(raw ?? '').replace(/\D/g, '').slice(0, 8)
  let out = digits.slice(0, 2)
  if (digits.length >= 2) out += '/' + digits.slice(2, 4)
  if (digits.length >= 4) out += '/' + digits.slice(4)
  return out
}

// Chrome has no Albanian date names (toLocaleDateString('sq-AL') falls back to English), so they are listed here.
export const MONTHS = ['Janar', 'Shkurt', 'Mars', 'Prill', 'Maj', 'Qershor', 'Korrik', 'Gusht', 'Shtator', 'Tetor', 'Nëntor', 'Dhjetor']
export const WEEKDAYS_SHORT = ['Die', 'Hën', 'Mar', 'Mër', 'Enj', 'Pre', 'Sht']
const WEEKDAYS = ['E diel', 'E hënë', 'E martë', 'E mërkurë', 'E enjte', 'E premte', 'E shtunë']

export const formatLongDate = (date) =>
  `${WEEKDAYS[date.getDay()]}, ${date.getDate()} ${MONTHS[date.getMonth()]} ${date.getFullYear()}`

export const todayForApi = () => formatDateForApi(formatDateForDisplay(new Date()))
