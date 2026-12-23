<template>
  <div>
    <div class="p-5 mb-6 border border-gray-200 rounded-2xl dark:border-gray-800 lg:p-6">
      <div class="flex flex-col gap-6 lg:flex-row lg:items-start">
        <div>
          <h4 class="text-lg font-semibold text-gray-800 dark:text-white/90 lg:mb-6">
            Informacioni Personal
          </h4>

          <div class="grid grid-cols-1 gap-4 lg:grid-cols-2 lg:gap-7 2xl:gap-x-32">
            <div>
              <p class="mb-2 text-xs leading-normal text-gray-500 dark:text-gray-400">Emri i Plotë</p>
              <p class="text-sm font-medium text-gray-800 dark:text-white/90">{{ authStore.fullName || '–' }}</p>
            </div>

            <div>
              <p class="mb-2 text-xs leading-normal text-gray-500 dark:text-gray-400">
                Telefoni
              </p>
              <p class="text-sm font-medium text-gray-800 dark:text-white/90">
                {{ authStore.phoneNumber || '–' }}
              </p>
            </div>

            <div>
              <p class="mb-2 text-xs leading-normal text-gray-500 dark:text-gray-400">
                Kategoria e Kredive
              </p>
              <p class="text-sm font-medium text-gray-800 dark:text-white/90">
                {{ authStore.profile?.category || '–' }}
              </p>
            </div>

            <div>
              <p class="mb-2 text-xs leading-normal text-gray-500 dark:text-gray-400">Vlefshëm Deri</p>
              <p class="text-sm font-medium text-gray-800 dark:text-white/90">
                {{ formatDate(authStore.profile?.validTo) }}
              </p>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { useAuthStore } from '@/stores/auth'

const authStore = useAuthStore()

const formatDate = (date) => {
  if (!date) return '–'
  try {
    return new Date(date).toLocaleDateString('sq-AL', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
    })
  } catch {
    return '–'
  }
}
</script>
