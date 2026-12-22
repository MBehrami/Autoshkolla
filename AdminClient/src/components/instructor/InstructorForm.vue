<template>
    <v-card>
        <v-card-title class="d-flex justify-space-between align-center sticky-header">
            <span>{{ isEdit ? 'Ndrysho instruktorin' : 'Regjistro instruktorin' }}</span>
            <v-btn icon="mdi-close" variant="text" @click="closeDialog"></v-btn>
        </v-card-title>
        <v-divider></v-divider>
        <v-card-text class="instructor-form-body">
            <v-form v-model="valid" ref="formRef" @submit.prevent="saveInstructor">
                <h3 class="form-section-title">Të dhënat personale</h3>
                <v-row class="form-row">
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="form.firstName"
                            label="Emri"
                            :rules="[rules.required]"
                            variant="outlined"
                            density="comfortable"
                            hide-details="auto"
                            clearable
                            required
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="form.parentName"
                            label="Emri i prindit"
                            variant="outlined"
                            clearable
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="form.lastName"
                            label="Mbiemri"
                            :rules="[rules.required]"
                            variant="outlined"
                            clearable
                            required
                        ></v-text-field>
                    </v-col>
                </v-row>
                <v-row class="form-row">
                    <v-col cols="12" md="4">
                        <DateInput v-model="form.dateOfBirth" label="Data e lindjes" required />
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="form.personalNumber"
                            label="Numri personal"
                            :rules="[rules.required, rules.personalNumber]"
                            variant="outlined"
                            clearable
                            required
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="form.phoneNumber"
                            label="Numri i telefonit"
                            variant="outlined"
                            clearable
                        ></v-text-field>
                    </v-col>
                </v-row>

                <h3 class="form-section-title">Llogaria & orari</h3>
                <v-row class="form-row">
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="form.email"
                            label="Emaili (përdorur për hyrjen)"
                            :rules="[rules.required]"
                            variant="outlined"
                            type="email"
                            :disabled="!!isEdit"
                            clearable
                            required
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4" v-if="!isEdit">
                        <v-text-field
                            v-model="form.initialPassword"
                            label="Fjalëkalimi fillestar"
                            :rules="isEdit ? [] : [rules.required, rules.password]"
                            variant="outlined"
                            type="password"
                            clearable
                            :required="!isEdit"
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-select
                            v-model="form.scheduleType"
                            :items="scheduleOptions"
                            label="Lloji i kontratës"
                            variant="outlined"
                            clearable
                        ></v-select>
                    </v-col>
                </v-row>

                <h3 class="form-section-title">Licenca</h3>
                <v-row class="form-row">
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="form.licenseNumber"
                            label="Numri i licensës"
                            variant="outlined"
                            clearable
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <DateInput v-model="form.licenseValidityDate" label="Data e skadimit" />
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            :model-value="form.licensePhotoPath ? 'Skedari u zgjodh' : ''"
                            label="Foto e licensës"
                            variant="outlined"
                            readonly
                            hint="Ngarkojeni me butonin më poshtë"
                        ></v-text-field>
                        <input type="file" ref="licenseFileRef" accept="image/*" class="d-none" @change="onLicenseFileChange" />
                        <v-btn variant="outlined" class="mt-1" @click="triggerLicenseUpload">Ngarko dokumentin</v-btn>
                    </v-col>
                </v-row>
            </v-form>
        </v-card-text>
        <v-divider></v-divider>
        <v-card-actions class="sticky-footer pa-4">
            <v-spacer></v-spacer>
            <v-btn variant="outlined" text="Anulo" color="primary" class="text-capitalize" @click="closeDialog"></v-btn>
            <v-btn variant="elevated" :disabled="!valid" :loading="loading" text="Ruaj" color="grey-darken-4" class="text-capitalize" @click="saveInstructor"></v-btn>
        </v-card-actions>
    </v-card>
</template>

<script setup>
import { useInstructorStore } from '@/store/InstructorStore';
import { useSettingStore } from '@/store/SettingStore';
import { storeToRefs } from 'pinia';
import { ref, watch, onMounted } from 'vue';
import API from '@/store/API';
import DateInput from '@/components/common/DateInput.vue';

const props = defineProps({
    modelValue: Boolean,
    instructor: Object,
    isEdit: Boolean,
    instructorId: Number
})

const emit = defineEmits(['update:modelValue', 'saved'])
const instructorStore = useInstructorStore()
const settingStore = useSettingStore()
const { loading } = storeToRefs(instructorStore)

const valid = ref(false)
const formRef = ref(null)
const licenseFileRef = ref(null)
const scheduleOptions = ['Orar të plotë', 'Honorar']

const form = ref({
    firstName: '',
    parentName: '',
    lastName: '',
    dateOfBirth: '',
    personalNumber: '',
    phoneNumber: '',
    email: '',
    initialPassword: '',
    scheduleType: '',
    licenseNumber: '',
    licenseValidityDate: '',
    licensePhotoPath: ''
})

const rules = {
    required: (v) => !!v || 'E detyrueshme',
    personalNumber: (v) => {
        if (!v) return true
        return /^\d{1,10}$/.test(v) || 'Vetëm numra, maksimumi 10 shifra'
    },
    password: (v) => (v && v.length >= 6) || 'Të paktën 6 karaktere'
}

const triggerLicenseUpload = () => { licenseFileRef.value?.click() }

const onLicenseFileChange = (e) => {
    const file = e.target?.files?.[0]
    if (!file) return
    const fd = new FormData()
    fd.append('file', file)
    API.post(import.meta.env.VITE_API_URL + '/api/Users/Upload', fd, { headers: { 'Content-Type': 'multipart/form-data' } })
        .then((res) => {
            const path = res.data?.dbPath || res.data
            if (path) form.value.licensePhotoPath = path
        })
        .catch(() => settingStore.toggleSnackbar({ status: true, msg: 'Ngarkimi dështoi' }))
}

const saveInstructor = async () => {
    const payload = { ...form.value }
    if (props.isEdit) {
        delete payload.initialPassword
        await instructorStore.updateInstructor(props.instructorId, payload)
    } else {
        await instructorStore.createInstructor(payload)
    }
    settingStore.toggleSnackbar({ status: true, msg: 'U ruajt me sukses' })
    emit('saved')
    closeDialog()
}

const closeDialog = () => {
    emit('update:modelValue', false)
    form.value = {
        firstName: '', parentName: '', lastName: '', dateOfBirth: '', personalNumber: '',
        phoneNumber: '', email: '', initialPassword: '', scheduleType: '', licenseNumber: '',
        licenseValidityDate: '', licensePhotoPath: ''
    }
}

watch(() => props.instructor, (val) => {
    if (val && props.isEdit) {
        form.value = {
            firstName: val.firstName ?? '',
            parentName: val.parentName ?? '',
            lastName: val.lastName ?? '',
            dateOfBirth: val.dateOfBirth ?? '',
            personalNumber: val.personalNumber ?? '',
            phoneNumber: val.phoneNumber ?? '',
            email: val.email ?? '',
            initialPassword: '',
            scheduleType: val.scheduleType ?? '',
            licenseNumber: val.licenseNumber ?? '',
            licenseValidityDate: val.licenseValidityDate ?? '',
            licensePhotoPath: val.licensePhotoPath ?? ''
        }
    }
}, { immediate: true, deep: true })

onMounted(() => {})
</script>

<style scoped>
.sticky-header {
    position: sticky;
    top: 0;
    z-index: 10;
    background: white;
    padding: 16px 24px;
    border-bottom: 1px solid rgba(0, 0, 0, 0.12);
}

.sticky-footer {
    position: sticky;
    bottom: 0;
    z-index: 10;
    background: white;
    padding: 16px 24px;
    border-top: 1px solid rgba(0, 0, 0, 0.12);
}

.instructor-form-body {
    max-height: 70vh;
    overflow-y: auto;
    padding: 16px 24px 24px;
}

.form-section-title {
    font-size: 0.95rem;
    font-weight: 600;
    color: rgba(0, 0, 0, 0.7);
    margin: 20px 0 12px 0;
    padding-bottom: 6px;
    border-bottom: 1px solid rgba(0, 0, 0, 0.08);
}

.form-section-title:first-child { margin-top: 0; }

.form-row { margin: 0 -6px; }

/* matches what .v-col matched under Vuetify 3: columns without a breakpoint size */
.form-row :deep(.v-col:not([class*='v-col--cols-sm'], [class*='v-col--cols-md'], [class*='v-col--cols-lg'], [class*='v-col--cols-xl'], [class*='v-col--cols-xxl'])) { padding: 6px 12px; }
</style>
