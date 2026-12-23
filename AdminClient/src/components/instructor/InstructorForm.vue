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
                        <v-password-input
                            v-model="form.initialPassword"
                            label="Fjalëkalimi fillestar"
                            :rules="[rules.required, rules.password]"
                            autocomplete="new-password"
                            required
                        ></v-password-input>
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
                        <v-file-input
                            v-model="licensePhoto"
                            label="Foto e licensës"
                            :rules="photoRules"
                            :accept="photoTypes.join()"
                            prepend-icon=""
                            prepend-inner-icon="mdi-camera"
                            :hint="form.licensePhotoPath ? 'Ka foto të ruajtur; zgjidhni një të re për ta ndryshuar' : 'JPG, PNG, GIF ose WEBP, deri në 5MB'"
                            persistent-hint
                            show-size
                        ></v-file-input>
                    </v-col>
                </v-row>
            </v-form>
        </v-card-text>
        <v-divider></v-divider>
        <v-card-actions class="sticky-footer pa-4">
            <v-spacer></v-spacer>
            <v-btn variant="outlined" text="Anulo" color="primary" class="text-capitalize" @click="closeDialog"></v-btn>
            <v-btn variant="elevated" :disabled="!valid" :loading="loading || uploading" text="Ruaj" color="primary" class="text-capitalize" @click="saveInstructor"></v-btn>
        </v-card-actions>
    </v-card>
</template>

<script setup>
import { useInstructorStore } from '@/store/InstructorStore';
import { useSettingStore } from '@/store/SettingStore';
import { useUserStore } from '@/store/UserStore';
import { storeToRefs } from 'pinia';
import { ref, watch, onMounted } from 'vue';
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
const userStore = useUserStore()
const { loading } = storeToRefs(instructorStore)
const { loading: uploading } = storeToRefs(userStore)

const valid = ref(false)
const formRef = ref(null)
const licensePhoto = ref(null)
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

// Same types and size limit as the Users/Upload endpoint
const photoTypes = ['.jpg', '.jpeg', '.png', '.gif', '.webp']
const photoRules = [
    (v) => !v || photoTypes.some((t) => v.name.toLowerCase().endsWith(t)) || 'Lejohen vetëm foto (.jpg, .png, .gif, .webp)',
    (v) => !v || v.size <= 5 * 1024 * 1024 || 'Fotoja nuk duhet të jetë më e madhe se 5MB',
]

const saveInstructor = async () => {
    const payload = { ...form.value }
    if (licensePhoto.value) {
        const fd = new FormData()
        fd.append('image', licensePhoto.value)
        const res = await userStore.imageUpload(fd)
        if (res.status != 200) {
            settingStore.toggleSnackbar({ status: true, msg: res.data.responseMsg })
            return
        }
        payload.licensePhotoPath = res.data.dbPath
    }
    let response
    if (props.isEdit) {
        delete payload.initialPassword
        response = await instructorStore.updateInstructor(props.instructorId, payload)
    } else {
        response = await instructorStore.createInstructor(payload)
    }
    if (response.status != 200) {
        settingStore.toggleSnackbar({ status: true, msg: response.data.responseMsg })
        return
    }
    settingStore.toggleSnackbar({ status: true, msg: 'U ruajt me sukses' })
    emit('saved')
    closeDialog()
}

const closeDialog = () => {
    emit('update:modelValue', false)
    licensePhoto.value = null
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
