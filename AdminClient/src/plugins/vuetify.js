/**
 * plugins/vuetify.js
 */
import '@mdi/font/css/materialdesignicons.css'
import { aliases, mdi } from 'vuetify/iconsets/mdi'
import 'vuetify/styles'
import '@/styles/vuetify-v3-compat.css'
import { createVuetify } from 'vuetify'
import { en } from 'vuetify/locale'
import { VuetifyDateAdapter } from 'vuetify/date/adapters/vuetify'
import sq from './sq'
import { formatLongDate, MONTHS, WEEKDAYS_SHORT } from '@/utils/date'

const monthShort = (d) => MONTHS[d.getMonth()].slice(0, 3)

class AlbanianDateAdapter extends VuetifyDateAdapter {
  getWeekdays(firstDayOfWeek) {
    const first = Number(firstDayOfWeek ?? 1)
    return WEEKDAYS_SHORT.map((_, i) => WEEKDAYS_SHORT[(first + i) % 7])
  }
}

export default createVuetify({
  locale: { locale: 'sq', fallback: 'en', messages: { sq, en } },
  date: {
    adapter: AlbanianDateAdapter,
    locale: { sq: 'sq-AL' },
    formats: {
      month: (d) => MONTHS[d.getMonth()],
      monthShort,
      monthAndYear: (d) => `${MONTHS[d.getMonth()]} ${d.getFullYear()}`,
      normalDateWithWeekday: (d) => `${WEEKDAYS_SHORT[d.getDay()]}, ${d.getDate()} ${monthShort(d)}`,
      fullDateWithWeekday: formatLongDate,
    },
  },
  // Vuetify 3 breakpoints, kept on purpose (see styles/vuetify-v3-compat.css)
  display: {
    thresholds: {
      md: 960,
      lg: 1280,
      xl: 1920,
      xxl: 2560,
    },
  },
  icons: {
    defaultSet: 'mdi',
    aliases,
    sets: { mdi },
  },
  theme: {
    defaultTheme: 'light',
    themes: {
      light: {
        colors: {
          primary: '#2563eb',
          'primary-darken-1': '#1d4ed8',
          secondary: '#64748b',
          'secondary-darken-1': '#475569',
          accent: '#8b5cf6',
          success: '#10b981',
          warning: '#f59e0b',
          error: '#ef4444',
          info: '#06b6d4',
          background: '#f1f5f9',
          surface: '#ffffff',
          'surface-variant': '#f8fafc',
          'on-surface-variant': '#000000',
          'on-background': '#1e293b',
          'on-surface': '#334155',
        },
      },
    },
  },
  defaults: {
    VCard: {
      rounded: 'lg',
      elevation: 0,
    },
    VBtn: {
      rounded: 'md', // 4px like the toolbar buttons; icon action buttons set rounded="lg"
      fontWeight: 500,
    },
    VTextField: {
      variant: 'outlined',
      density: 'compact',
      hideDetails: 'auto',
      color: 'primary',
    },
    VPasswordInput: {
      variant: 'outlined',
      density: 'compact',
      hideDetails: 'auto',
      color: 'primary',
    },
    VSelect: {
      variant: 'outlined',
      density: 'compact',
      hideDetails: 'auto',
      color: 'primary',
    },
    VAutocomplete: {
      variant: 'outlined',
      density: 'compact',
      hideDetails: 'auto',
      color: 'primary',
    },
    VTextarea: {
      variant: 'outlined',
      density: 'compact',
      hideDetails: 'auto',
      color: 'primary',
    },
    VFileInput: {
      variant: 'outlined',
      density: 'compact',
      hideDetails: 'auto',
      color: 'primary',
    },
    VSwitch: {
      color: 'success',
      baseColor: 'grey',
    },
    VDataTable: {
      hover: true,
    },
  },
})
