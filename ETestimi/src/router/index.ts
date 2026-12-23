import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  scrollBehavior(to, from, savedPosition) {
    return savedPosition || { left: 0, top: 0 }
  },
  routes: [
    {
      path: '/',
      redirect: '/signin',
    },
    {
      path: '/dashboard',
      name: 'Dashboard',
      component: () => import('../views/Dashboard.vue'),
      meta: {
        title: 'Paneli',
      },
    },
    {
      path: '/exams',
      name: 'Exams',
      component: () => import('../views/Exams/Exams.vue'),
      meta: {
        title: 'Testet',
      },
    },
    {
      path: '/exams/:category',
      name: 'Exams By Category',
      component: () => import('../views/Exams/Exams.vue'),
      meta: {
        title: 'Testet',
      },
    },
    {
      path: '/exams/:category/:examId',
      name: 'Exam Attempt',
      component: () => import('../views/Exams/ExamAttempt.vue'),
      meta: {
        title: 'Plotësimi i Testit',
      },
    },
    {
      path: '/profile',
      name: 'Profile',
      component: () => import('../views/Others/UserProfile.vue'),
      meta: {
        title: 'Profili',
      },
    },
    {
      path: '/form-elements',
      name: 'Form Elements',
      component: () => import('../views/Forms/FormElements.vue'),
      meta: {
        title: 'Form Elements',
      },
    },
    {
      path: '/basic-tables',
      name: 'Basic Tables',
      component: () => import('../views/Tables/BasicTables.vue'),
      meta: {
        title: 'Basic Tables',
      },
    },
    {
      path: '/line-chart',
      name: 'Line Chart',
      component: () => import('../views/Chart/LineChart/LineChart.vue'),
    },
    {
      path: '/bar-chart',
      name: 'Bar Chart',
      component: () => import('../views/Chart/BarChart/BarChart.vue'),
    },
    {
      path: '/alerts',
      name: 'Alerts',
      component: () => import('../views/UiElements/Alerts.vue'),
      meta: {
        title: 'Alerts',
      },
    },
    {
      path: '/avatars',
      name: 'Avatars',
      component: () => import('../views/UiElements/Avatars.vue'),
      meta: {
        title: 'Avatars',
      },
    },
    {
      path: '/badge',
      name: 'Badge',
      component: () => import('../views/UiElements/Badges.vue'),
      meta: {
        title: 'Badge',
      },
    },

    {
      path: '/buttons',
      name: 'Buttons',
      component: () => import('../views/UiElements/Buttons.vue'),
      meta: {
        title: 'Buttons',
      },
    },

    {
      path: '/images',
      name: 'Images',
      component: () => import('../views/UiElements/Images.vue'),
      meta: {
        title: 'Images',
      },
    },
    {
      path: '/videos',
      name: 'Videos',
      component: () => import('../views/UiElements/Videos.vue'),
      meta: {
        title: 'Videos',
      },
    },
    {
      path: '/blank',
      name: 'Blank',
      component: () => import('../views/Pages/BlankPage.vue'),
      meta: {
        title: 'Blank',
      },
    },

    {
      path: '/error-404',
      name: '404 Error',
      component: () => import('../views/Errors/FourZeroFour.vue'),
      meta: {
        title: 'Faqja nuk u gjet',
      },
    },

    {
      path: '/signin',
      name: 'Signin',
      component: () => import('../views/Auth/Signin.vue'),
      meta: {
        title: 'Kyçja',
        public: true,
      },
    },
    {
      path: '/:pathMatch(.*)*',
      name: 'Not Found',
      component: () => import('../views/Errors/FourZeroFour.vue'),
      meta: {
        title: 'Faqja nuk u gjet',
      },
    },
  ],
})

export default router

router.beforeEach((to, from, next) => {
  const authStore = useAuthStore()
  const authed = authStore.isAuthenticated

  if (to.path === '/signin' && authed) {
    next('/dashboard')
    return
  }

  if (!to.meta?.public && !authed) {
    next('/signin')
    return
  }

  document.title = `${to.meta.title || 'ETestimi - Autoshkolla Linda'} | ETestimi - Autoshkolla Linda`
  next()
})
