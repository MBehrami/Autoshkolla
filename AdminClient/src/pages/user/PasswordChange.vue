<template>
    <v-container>
        <div class="mb-6">
            <div class="text-h5 font-weight-bold text-grey-darken-3">Ndryshimi i fjalëkalimit</div>
        </div>
        <v-form ref="form" v-model="valid" @submit.prevent="changePassword">
            <v-row>
                <v-col cols="12" md="6">
                    <v-password-input v-model="passwordForm.currentPassword" :rules="[(v) => !!v || 'Fjalëkalimi aktual është i detyrueshëm']"
                        label="Fjalëkalimi aktual" required></v-password-input>
                </v-col>
            </v-row>
            <v-row>
                <v-col cols="12" md="6">
                    <v-password-input v-model="passwordForm.password" :rules="passwordRules" label="Fjalëkalimi"
                        autocomplete="new-password" v-bind="matchColors" required></v-password-input>
                </v-col>
                <v-col cols="12" md="6">
                    <v-password-input v-model="passwordForm.passwordConfirm" :rules="passwordRules" label="Konfirmo Fjalëkalimin"
                        autocomplete="new-password" :error-messages="mismatchError" v-bind="matchColors" required></v-password-input>
                </v-col>
            </v-row>
            <v-row>
                <v-col cols="12" class="d-flex ga-2">
                    <v-btn :disabled="loading || !isChanged" text="Anulo" variant="outlined" color="primary" class="text-capitalize"
                        @click="form.reset()">
                    </v-btn>
                    <v-btn :disabled="!valid" :loading="loading" text="Ruaj" type="submit" color="primary"
                        class="text-capitalize">
                    </v-btn>
                </v-col>
            </v-row>
        </v-form>
    </v-container>
</template>

<script setup>
import { computed, ref } from 'vue';
import { useUserStore } from '@/store/UserStore';
import { useSettingStore } from '@/store/SettingStore';
import { storeToRefs } from 'pinia';

const userStore = useUserStore()
const settingStore = useSettingStore()
const form = ref(null)
const valid = ref(false)
const passwordRules = [
    (v) => !!v || 'Fjalëkalimi është i detyrueshëm',
    (v) => (v && v.length >= 6) || 'Fjalëkalimi duhet të jetë më i gjatë se 6 karaktere',
]
const passwordForm = ref({
    currentPassword: '',
    password: '',
    passwordConfirm: ''
})
const isChanged = computed(() => Object.values(passwordForm.value).some(Boolean))
// Not a rule: Vuetify re-checks rules only when the field itself changes, not when the other password does
const mismatchError = computed(() => {
    const { password, passwordConfirm } = passwordForm.value
    return passwordConfirm && password !== passwordConfirm ? 'Fjalëkalimet nuk përputhen' : ''
})
const matchColors = computed(() => {
    const { password, passwordConfirm } = passwordForm.value
    const matches = password === passwordConfirm && passwordRules.every((rule) => rule(password) === true)
    return matches ? { color: 'success', baseColor: 'success', class: 'passwords-match' } : {}
})
const { loading } = storeToRefs(userStore)

const changePassword = () => {
    if (!valid.value) return
    const obj = {
        currentPassword: passwordForm.value.currentPassword,
        password: passwordForm.value.password,
        userId: localStorage.getItem('userId')
    }
    userStore.passwordChange(obj)
        .then(response => {
            settingStore.toggleSnackbar({ status: true, msg: response.data.responseMsg })
            if (response.status == 200) form.value.reset()
        })
}
</script>

<style scoped>
.passwords-match :deep(.v-field .v-field__outline) {
    --v-field-border-opacity: 1;
}

.passwords-match :deep(.v-field-label),
.passwords-match :deep(.v-field__append-inner > .v-icon) {
    opacity: 1;
}

.passwords-match :deep(.v-password-input__toggle) {
    color: rgb(var(--v-theme-success));
}
</style>
