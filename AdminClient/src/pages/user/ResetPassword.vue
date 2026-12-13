<template>
    <div class="reset-page">
        <v-card min-width="350" max-width="420" class="py-4" elevation="10">
            <v-card-title class="text-center">
                <div class="d-flex justify-center"><v-img @click="router.push({ name: 'SignIn' })" :src="logo"
                        max-height="50" max-width="70" class="cursor-pointer"></v-img></div>
                <div class="text-h6 font-weight-bold">{{ appInfo.siteTitle }}</div>
                <div class="text-body-2 text-medium-emphasis">Vendosni fjalëkalimin e ri</div>
            </v-card-title>
            <v-form v-model="valid" @submit.prevent="passwordReset">
                <v-card-text>
                    <v-text-field v-model="password" :rules="passwordRules" label="Fjalëkalimi i ri"
                        variant="underlined" append-inner-icon="mdi-lock" type="password" autocomplete="new-password" required>
                    </v-text-field>
                    <v-text-field v-model="confirmPassword" :rules="[...passwordRules, (v) => v === password || 'Fjalëkalimet nuk përputhen']"
                        label="Konfirmo fjalëkalimin" variant="underlined" append-inner-icon="mdi-lock" type="password"
                        autocomplete="new-password" required>
                    </v-text-field>
                </v-card-text>
                <v-card-actions class="pt-0 flex-column">
                    <v-btn :disabled="!valid" :loading="loading" block rounded variant="elevated" text="Ndrysho fjalëkalimin"
                        type="submit" color="grey-darken-3" class="text-none mt-4">
                    </v-btn>
                    <v-btn variant="text" class="text-none mt-2" :to="{ name: 'SignIn' }">Kthehu te hyrja</v-btn>
                </v-card-actions>
            </v-form>
        </v-card>
    </div>
</template>

<script setup>
import { useRoute, useRouter } from 'vue-router';
import { useUserStore } from '@/store/UserStore';
import { useSettingStore } from '@/store/SettingStore';
import { computed, ref } from 'vue';

const route = useRoute()
const router = useRouter()
const userStore = useUserStore()
const settingStore = useSettingStore()
const notify = (msg) => settingStore.toggleSnackbar({ status: true, msg })
const appInfo = ref({})
const valid = ref(false)
const loading = ref(false)
const password = ref('')
const confirmPassword = ref('')
const passwordRules = [
    (v) => !!v || 'Fjalëkalimi është i detyrueshëm',
    (v) => (v && v.length >= 6) || 'Fjalëkalimi duhet të ketë të paktën 6 karaktere',
]

settingStore.fetchSiteSettings().then((response) => (appInfo.value = response.data))
const logo = computed(() => import.meta.env.VITE_API_URL + (appInfo.value.logoPath ?? ''))

const passwordReset = async () => {
    loading.value = true
    try {
        const { data } = await userStore.resetPassword(route.params.token, password.value)
        notify(data.responseMsg)
        router.push({ name: 'SignIn' })
    } catch (e) {
        notify(e.response?.data?.responseMsg ?? 'Ndodhi një gabim. Provoni përsëri.')
    } finally {
        loading.value = false
    }
}
</script>

<style scoped>
.reset-page {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    min-height: 100vh;
}
</style>
