// Centralized date handling for the whole app.
//
// Display/entry format is ALWAYS `DD/MM/YYYY` (day / month / year).
// On the wire we keep two backend-compatible shapes:
//   - 'dot'  -> `dd.MM.yyyy`   (default; matches the NVARCHAR date columns)
//   - 'iso'  -> `YYYY-MM-DD`    (for real DATETIME2 date-only fields)
//
// All conversions are string based. We NEVER do `new Date("25/12/2026")`,
// because day-first strings are parsed inconsistently across browsers and
// would introduce timezone drift for date-only values.

export const DATE_MESSAGES = {
  // Wrong shape / partial / letters / wrong separators / wrong order.
  format: 'Ju lutem shkruani datën në formatin DD/MM/YYYY.',
  // Correct shape but the calendar date does not exist (e.g. 31/04, 29/02 non-leap).
  invalid: 'Data e vendosur nuk është valide.',
  // Empty value on a required field.
  required: 'Data është e obliguar.',
}

const DISPLAY_RE = /^(\d{2})\/(\d{2})\/(\d{4})$/

function pad2(value) {
  return String(value).padStart(2, '0')
}

// Number of days in a given 1-based month, leap-year aware.
// Uses local Date arithmetic only (no parsing / no timezone conversion).
function daysInMonth(month, year) {
  return new Date(year, month, 0).getDate()
}

// Validates a real calendar date written as `DD/MM/YYYY`.
// Rejects wrong order, wrong separators, partial values, letters, and
// impossible dates (32/01, 00/12, 15/13, 31/04, 29/02 on non-leap years).
export function isValidDateInput(str) {
  if (typeof str !== 'string') return false
  const match = DISPLAY_RE.exec(str.trim())
  if (!match) return false
  const day = Number(match[1])
  const month = Number(match[2])
  const year = Number(match[3])
  if (month < 1 || month > 12) return false
  if (year < 1000 || year > 9999) return false
  if (day < 1 || day > daysInMonth(month, year)) return false
  return true
}

// Parses `DD/MM/YYYY` into `{ day, month, year }` (numbers) or null if invalid.
export function parseDateInput(str) {
  if (!isValidDateInput(str)) return null
  const match = DISPLAY_RE.exec(str.trim())
  return { day: Number(match[1]), month: Number(match[2]), year: Number(match[3]) }
}

// Converts a valid `DD/MM/YYYY` string to the format the backend expects.
// Returns '' when the input is not a valid date.
export function formatDateForApi(str, format = 'dot') {
  const parsed = parseDateInput(str)
  if (!parsed) return ''
  const dd = pad2(parsed.day)
  const mm = pad2(parsed.month)
  const yyyy = String(parsed.year)
  if (format === 'iso') return `${yyyy}-${mm}-${dd}`
  return `${dd}.${mm}.${yyyy}`
}

// Converts almost any stored/received date shape to the canonical
// `DD/MM/YYYY` display string, WITHOUT timezone drift for date-only values.
// Accepts: Date, `dd.MM.yyyy`, `DD/MM/YYYY`, `YYYY-MM-DD`, ISO datetime, `dd-MM-yyyy`.
export function formatDateForDisplay(value) {
  if (value === null || value === undefined || value === '') return ''

  if (value instanceof Date) {
    if (Number.isNaN(value.getTime())) return ''
    return `${pad2(value.getDate())}/${pad2(value.getMonth() + 1)}/${value.getFullYear()}`
  }

  const str = String(value).trim()
  if (!str) return ''

  // Already DD/MM/YYYY (or D/M/YYYY)
  let m = /^(\d{1,2})\/(\d{1,2})\/(\d{4})$/.exec(str)
  if (m) return `${pad2(m[1])}/${pad2(m[2])}/${m[3]}`

  // dd.MM.yyyy (legacy NVARCHAR storage format)
  m = /^(\d{1,2})\.(\d{1,2})\.(\d{4})$/.exec(str)
  if (m) return `${pad2(m[1])}/${pad2(m[2])}/${m[3]}`

  // YYYY-MM-DD or full ISO datetime -> take the date part only (no Date parsing).
  m = /^(\d{4})-(\d{2})-(\d{2})/.exec(str)
  if (m) return `${m[3]}/${m[2]}/${m[1]}`

  // dd-MM-yyyy fallback
  m = /^(\d{1,2})-(\d{1,2})-(\d{4})$/.exec(str)
  if (m) return `${pad2(m[1])}/${pad2(m[2])}/${m[3]}`

  return str
}

// Display for true datetime values as `DD/MM/YYYY HH:mm`.
// Real timestamps (with a time part) are shown in local time; date-only
// values fall back to timezone-safe date formatting.
export function formatDateTimeForDisplay(value) {
  if (value === null || value === undefined || value === '') return ''

  let d = null
  if (value instanceof Date) {
    d = value
  } else if (/[T ]\d{2}:\d{2}/.test(String(value))) {
    const parsed = new Date(String(value))
    if (!Number.isNaN(parsed.getTime())) d = parsed
  }

  if (d) {
    return `${pad2(d.getDate())}/${pad2(d.getMonth() + 1)}/${d.getFullYear()} ` +
      `${pad2(d.getHours())}:${pad2(d.getMinutes())}`
  }

  return formatDateForDisplay(value)
}

// Converts a valid `DD/MM/YYYY` string to a `YYYY-MM-DD` string suitable for
// the Vuetify v-date-picker model. Returns null when invalid/empty.
export function toPickerModel(displayStr) {
  const parsed = parseDateInput(displayStr)
  if (!parsed) return null
  return `${parsed.year}-${pad2(parsed.month)}-${pad2(parsed.day)}`
}

// Progressive input mask: keeps digits only and inserts `/` automatically.
// "2"->"2", "25"->"25/", "251"->"25/1", "2512"->"25/12/", "25122026"->"25/12/2026".
export function maskDateInput(raw) {
  const digits = String(raw ?? '').replace(/\D/g, '').slice(0, 8)
  let out = digits.slice(0, 2)
  if (digits.length >= 2) out += '/'
  if (digits.length > 2) out += digits.slice(2, 4)
  if (digits.length >= 4) out += '/'
  if (digits.length > 4) out += digits.slice(4, 8)
  return out
}

// Today as a canonical `DD/MM/YYYY` display string.
export function todayForDisplay() {
  const d = new Date()
  return `${pad2(d.getDate())}/${pad2(d.getMonth() + 1)}/${d.getFullYear()}`
}

// Today in a backend format ('dot' by default, or 'iso').
export function todayForApi(format = 'dot') {
  return formatDateForApi(todayForDisplay(), format)
}

// Comparable numeric key (YYYYMMDD) for sorting mixed date strings.
// Returns 0 for values that cannot be parsed.
export function dateSortKey(value) {
  const display = formatDateForDisplay(value)
  const parsed = parseDateInput(display)
  if (!parsed) return 0
  return parsed.year * 10000 + parsed.month * 100 + parsed.day
}
