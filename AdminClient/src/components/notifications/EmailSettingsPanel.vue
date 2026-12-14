<template>
    <v-form v-model="valid" @submit.prevent="save">
        <v-row>
            <v-col cols="12">
                <v-switch v-model="form.isEnabled" color="success" base-color="grey" label="Dërgimi i email-eve aktiv" hide-details inset></v-switch>
            </v-col>
            <v-col cols="12" md="4" sm="6">
                <v-text-field v-model="form.host" label="Host SMTP" :rules="[required]" variant="underlined"></v-text-field>
            </v-col>
            <v-col cols="12" md="2" sm="6">
                <v-text-field v-model.number="form.port" label="Port" type="number" :rules="[required]" variant="underlined"></v-text-field>
            </v-col>
            <v-col cols="12" md="3" sm="6">
                <v-select v-model="form.securityMode" :items="securityModes" label="Siguria" variant="underlined"></v-select>
            </v-col>
            <v-col cols="12" md="3" sm="6">
                <v-text-field v-model="form.username" label="Përdoruesi (bosh = email-i dërgues)" variant="underlined"></v-text-field>
            </v-col>
            <v-col cols="12" md="4" sm="6">
                <v-text-field v-model="form.password" label="Fjalëkalimi" type="password" variant="underlined" autocomplete="new-password"
                    :hint="hasPassword ? 'Fjalëkalimi është ruajtur. Lëreni bosh për ta mbajtur.' : 'Nuk ka fjalëkalim të ruajtur.'"
                    persistent-hint></v-text-field>
            </v-col>
            <v-col cols="12" md="4" sm="6">
                <v-text-field v-model="form.fromEmail" label="Email-i dërgues" :rules="[required, email]" variant="underlined"></v-text-field>
            </v-col>
            <v-col cols="12" md="4" sm="6">
                <v-text-field v-model="form.fromName" label="Emri i dërguesit" variant="underlined"></v-text-field>
            </v-col>
        </v-row>
        <v-row>
            <v-col cols="12" class="d-flex ga-2">
                <v-btn :disabled="!valid" :loading="saving" text="Ruaj" type="submit" color="primary" class="text-capitalize"></v-btn>
                <v-btn text="Dërgo email testues" color="grey-darken-3" variant="elevated" class="text-none" prepend-icon="mdi-email-fast-outline"
                    @click="openTest"></v-btn>
            </v-col>
        </v-row>
    </v-form>

    <v-dialog v-model="testDialog" max-width="500">
        <v-form v-model="testValid" @submit.prevent="sendTest">
            <v-card title="Dërgo email testues">
                <v-card-text>
                    <v-text-field v-model="testTo" label="Dërgo te (email)" :rules="[required, email]" variant="underlined" autofocus></v-text-field>
                </v-card-text>
                <v-card-actions>
                    <v-spacer></v-spacer>
                    <v-btn variant="outlined" text="Mbyll" @click="testDialog = false"></v-btn>
                    <v-btn :disabled="!testValid" :loading="testing" text="Dërgo" type="submit" color="primary" variant="elevated"></v-btn>
                </v-card-actions>
            </v-card>
        </v-form>
    </v-dialog>
</template>

<script setup>
import { ref } from 'vue'
import { useNotificationStore } from '@/store/NotificationStore'
import { useSettingStore } from '@/store/SettingStore'

const store = useNotificationStore()
const settingStore = useSettingStore()
const notify = (msg) => settingStore.toggleSnackbar({ status: true, msg })

const valid = ref(false)
const saving = ref(false)
const testing = ref(false)
const hasPassword = ref(false)
const securityModes = ref([])
const form = ref({ isEnabled: false, host: '', port: 587, securityMode: 'StartTls', username: '', password: '', fromEmail: '', fromName: '' })
const required = (v) => (v !== '' && v != null) || 'I Nevojshëm'
const email = (v) => /.+@.+\..+/.test(v) || 'Email duhet të jetë i vlefshëm'

const load = async () => {
    const { data } = await store.getEmailSettings()
    const { hasPassword: has, securityModes: modes, ...rest } = data
    form.value = { ...rest, password: '' }
    hasPassword.value = has
    securityModes.value = modes
}

const save = async () => {
    saving.value = true
    try {
        const { data } = await store.updateEmailSettings(form.value)
        notify(data.responseMsg)
        await load()
    } catch (e) {
        notify(e.response?.data?.responseMsg ?? 'Ruajtja dështoi')
    } finally {
        saving.value = false
    }
}

const testDialog = ref(false)
const testValid = ref(false)
const testTo = ref('')
const openTest = () => {
    testTo.value = JSON.parse(localStorage.getItem('profile') || '{}')?.obj?.email ?? ''
    testDialog.value = true
}

// Uses the saved settings, so save first.
const sendTest = async () => {
    testing.value = true
    try {
        const { data } = await store.sendTestEmail(testTo.value.trim())
        notify(data.responseMsg)
        if (data.status === 'success') testDialog.value = false
    } catch (e) {
        notify(e.response?.data?.responseMsg ?? 'Dërgimi dështoi')
    } finally {
        testing.value = false
    }
}

load()
</script>
