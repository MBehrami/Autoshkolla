<template>
    <v-card>
        <v-card-title class="d-flex justify-space-between align-center sticky-header">
            <span>{{ isEdit ? 'Ndrysho të dhënat e kandidatit' : 'Regjistro kandidatë' }}</span>
            <v-btn icon="mdi-close" variant="text" @click="closeDialog"></v-btn>
        </v-card-title>
        <v-divider></v-divider>
        <v-card-text class="candidate-form-body">
            <v-form v-model="valid" ref="formRef" @submit.prevent="saveCandidate">
                <!-- Personal info -->
                <h3 class="form-section-title">Të dhënat personale</h3>
                <v-row class="form-row">
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="candidateForm.serialNumber"
                            label="Nr. Rendor"
                            :rules="[rules.serialNumber]"
                            variant="outlined"
                            density="comfortable"
                            hide-details="auto"
                            clearable
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="candidateForm.firstName"
                            label="Emri"
                            :rules="[rules.required]"
                            variant="outlined"
                            clearable
                            required
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="candidateForm.parentName"
                            label="Emri i prindit"
                            variant="outlined"
                            clearable
                        ></v-text-field>
                    </v-col>
                </v-row>
                <v-row class="form-row">
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="candidateForm.lastName"
                            label="Mbiemri"
                            :rules="[rules.required]"
                            variant="outlined"
                            clearable
                            required
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <DateInput
                            v-model="candidateForm.dateOfBirth"
                            label="Data e lindjes"
                            required
                        />
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="candidateForm.personalNumber"
                            label="Personal Number"
                            :rules="[rules.required, rules.personalNumber]"
                            variant="outlined"
                            clearable
                            required
                        ></v-text-field>
                    </v-col>
                </v-row>
                <v-row class="form-row">
                    <v-col cols="12" md="4">
                        <DateInput
                            v-model="candidateForm.registrationDate"
                            label="Data e regjistrimit"
                            required
                        />
                    </v-col>
                </v-row>
                <!-- Contact -->
                <h3 class="form-section-title">Numri i telefonit & komuna</h3>
                <v-row class="form-row">
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="candidateForm.phoneNumber"
                            label="Numri i telefonit"
                            variant="outlined"
                            clearable
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="candidateForm.placeOfBirth"
                            label="Vendi i lindjes"
                            variant="outlined"
                            clearable
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="candidateForm.address"
                            label="Komuna"
                            variant="outlined"
                            clearable
                        ></v-text-field>
                    </v-col>
                </v-row>
                <!-- Category, instructor, vehicle -->
                <h3 class="form-section-title">Të dhënat tjera</h3>
                <v-row class="form-row">
                    <v-col cols="12" md="4">
                        <v-select
                            v-model="categorySelect"
                            :items="categories"
                            item-title="categoryName"
                            item-value="categoryId"
                            label="Kategoria"
                            :rules="[rules.required]"
                            variant="outlined"
                            return-object
                            clearable
                            required
                        ></v-select>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-select
                            v-model="instructorSelect"
                            :items="instructors"
                            item-title="fullName"
                            item-value="userId"
                            label="Instruktori"
                            variant="outlined"
                            return-object
                            clearable
                        ></v-select>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-select
                            v-model="candidateForm.vehicleType"
                            :items="['Manual', 'Automatic']"
                            label="Lloji i vetures"
                            variant="outlined"
                            clearable
                        ></v-select>
                    </v-col>
                </v-row>
                <v-row density="compact">
                    <v-col cols="12" md="4">
                        <v-select
                            v-model="candidateForm.paymentMethod"
                            :items="['Bank', 'Cash']"
                            label="Metoda e pagesës"
                            variant="outlined"
                            clearable
                        ></v-select>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model.number="candidateForm.practicalHours"
                            label="Orët praktike"
                            type="number"
                            variant="outlined"
                            clearable
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model.number="candidateForm.totalServiceAmount"
                            label="Pagesa e shërbimit"
                            :rules="[rules.required]"
                            type="number"
                            variant="outlined"
                            clearable
                            required
                        ></v-text-field>
                    </v-col>
                </v-row>

                <!-- Installments -->
                <h3 class="form-section-title">Pagesat</h3>
                <v-row class="form-row">
                    <v-col cols="12" md="6">
                        <v-text-field
                            v-model.number="installments[0].amount"
                            label="Pagesa - Kësti 1"
                            type="number"
                            variant="outlined"
                            :disabled="installmentsDisabled[0]"
                            clearable
                            @update:model-value="validateInstallments"
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="6">
                        <DateInput
                            v-model="installments[0].installmentDate"
                            label="Data e pagesës - Kësti 1"
                            :disabled="installmentsDisabled[0]"
                        />
                    </v-col>
                </v-row>
                <v-row class="form-row">
                    <v-col cols="12" md="6">
                        <v-text-field
                            v-model.number="installments[1].amount"
                            label="Pagesa - Kësti 2"
                            type="number"
                            variant="outlined"
                            :disabled="installmentsDisabled[1]"
                            clearable
                            @update:model-value="validateInstallments"
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="6">
                        <DateInput
                            v-model="installments[1].installmentDate"
                            label="Data e pagesës - Kësti 2"
                            :disabled="installmentsDisabled[1]"
                        />
                    </v-col>
                </v-row>
                <v-row class="form-row">
                    <v-col cols="12" md="6">
                        <v-text-field
                            v-model.number="installments[2].amount"
                            label="Pagesa - Kësti 3"
                            type="number"
                            variant="outlined"
                            :disabled="installmentsDisabled[2]"
                            clearable
                            @update:model-value="validateInstallments"
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="6">
                        <DateInput
                            v-model="installments[2].installmentDate"
                            label="Data e pagesës - Kësti 3"
                            :disabled="installmentsDisabled[2]"
                        />
                    </v-col>
                </v-row>
                <v-row v-if="installmentError" class="form-row">
                    <v-col cols="12">
                        <v-alert type="error" density="compact">{{ installmentError }}</v-alert>
                    </v-col>
                </v-row>

                <!-- Additional Payments -->
                <h3 class="form-section-title">Pagesa tjera</h3>
                <v-row class="form-row">
                    <v-col cols="12" md="3">
                        <v-text-field
                            v-model.number="candidateForm.docWithdrawalAmount"
                            label="Pagesa e terheqjes së dokumentëve"
                            type="number"
                            variant="outlined"
                            clearable
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="3">
                        <DateInput
                            v-model="candidateForm.docWithdrawalDate"
                            label="Data e pagesës së terheqjes së dokumentëve"
                        />
                    </v-col>
                    <v-col cols="12" md="3">
                        <v-text-field
                            v-model.number="candidateForm.drivingPaymentAmount"
                            label="Pagesa e vozitjes"
                            type="number"
                            variant="outlined"
                            clearable
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="3">
                        <DateInput
                            v-model="candidateForm.drivingPaymentDate"
                            label="Data e pagesës së vozitjes"
                        />
                    </v-col>
                </v-row>

                <!-- Available Schedule / Free Hours -->
                <h3 class="form-section-title">Shënime shtesë</h3>
                <v-row class="form-row">
                    <v-col cols="12">
                        <v-textarea
                            v-model="candidateForm.availableSchedule"
                            label="Shënime shtesë rreth orarit të lirë të kandidatit"
                            placeholder="psh. Hënë 14:00–18:00, shtunë 14:00–18:00, javën e parë 14:00–18:00, javën e dytë 14:00–18:00"
                            variant="outlined"
                            rows="3"
                            auto-grow
                            hide-details="auto"
                            clearable
                        ></v-textarea>
                    </v-col>
                </v-row>
            </v-form>
        </v-card-text>
        <v-divider></v-divider>
        <v-card-actions class="sticky-footer pa-4">
            <v-spacer></v-spacer>
            <v-btn variant="outlined" text="Cancel" color="primary" class="text-capitalize" @click="closeDialog"></v-btn>
            <v-btn variant="elevated" :disabled="!valid || !!installmentError" :loading="loading" text="Regjistro" color="grey-darken-4"
                class="text-capitalize" @click="saveCandidate"></v-btn>
        </v-card-actions>
    </v-card>
</template>

<script setup>
import { useCandidateStore } from '@/store/CandidateStore';
import { useSettingStore } from '@/store/SettingStore';
import { extractApiMessage, extractBodyMessage, isBusinessError } from '@/helper/ApiError';
import { storeToRefs } from 'pinia';
import { ref, watch, onMounted } from 'vue';
import DateInput from '@/components/common/DateInput.vue';
import { todayForApi } from '@/utils/date';

const props = defineProps({
    modelValue: Boolean,
    candidate: Object,
    isEdit: Boolean,
    candidateId: Number
})

const emit = defineEmits(['update:modelValue', 'saved'])

const candidateStore = useCandidateStore()
const settingStore = useSettingStore()
const { loading } = storeToRefs(candidateStore)

const valid = ref(false)
const formRef = ref(null)
const categories = ref([])
const instructors = ref([])
const categorySelect = ref(null)
const instructorSelect = ref(null)
const installmentError = ref('')
const installmentsDisabled = ref([false, false, false])

const candidateForm = ref({
    serialNumber: '',
    firstName: '',
    parentName: '',
    lastName: '',
    dateOfBirth: '',
    personalNumber: '',
    phoneNumber: '',
    placeOfBirth: '',
    address: 'Prishtinë',
    registrationDate: todayForApi(),
    categoryId: null,
    instructorId: null,
    vehicleType: '',
    paymentMethod: '',
    practicalHours: null,
    totalServiceAmount: 0,
    docWithdrawalAmount: null,
    docWithdrawalDate: '',
    drivingPaymentAmount: null,
    drivingPaymentDate: '',
    availableSchedule: ''
})

const installments = ref([
    { installmentNumber: 1, amount: 0, installmentDate: '' },
    { installmentNumber: 2, amount: 0, installmentDate: '' },
    { installmentNumber: 3, amount: 0, installmentDate: '' }
])

const rules = {
    required: (v) => !!v || 'Required',
    serialNumber: (v) => {
        if (!v) return true
        return /^\d{1,4}$/.test(v) || 'Must be numbers only, max 4 digits'
    },
    personalNumber: (v) => {
        if (!v) return true
        return /^\d{1,10}$/.test(v) || 'Must be numbers only, max 10 digits'
    }
}

const PAYMENT_EPSILON = 0.001

const validateInstallments = () => {
    installmentError.value = ''
    const total = Number(candidateForm.value.totalServiceAmount) || 0
    const amounts = installments.value.map(inst => Number(inst.amount) || 0)
    const sum = amounts.reduce((a, b) => a + b, 0)

    if (sum - total > PAYMENT_EPSILON) {
        installmentError.value = 'Shuma e kësteve nuk duhet të tejkalojë pagesën totale të shërbimit.'
    }

    // Disable a later installment only when previous ones already cover the full
    // amount AND it is empty; a field that holds a value stays editable.
    let running = 0
    for (let i = 0; i < installments.value.length; i++) {
        const prevCoverAll = total > 0 && running >= total - PAYMENT_EPSILON
        installmentsDisabled.value[i] = i > 0 && prevCoverAll && amounts[i] === 0
        running += amounts[i]
    }

    return !installmentError.value
}

const loadCategories = () => {
    candidateStore.getCategories()
        .then((response) => {
            if (response.data && (response.data.status === 'error' || response.data.responseMsg)) {
                settingStore.toggleSnackbar({ status: true, msg: response.data.responseMsg || 'Error loading categories' })
                return
            }
            const raw = (response.data && response.data.data) ? response.data.data : (Array.isArray(response.data) ? response.data : [])
            categories.value = raw.map((c) => ({
                categoryId: c.categoryId ?? c.CategoryId,
                categoryName: c.categoryName ?? c.CategoryName ?? String(c.categoryId ?? c.CategoryId ?? '')
            })).filter((c) => c.categoryId != null)
        })
        .catch((error) => {
            settingStore.toggleSnackbar({ status: true, msg: error?.response?.data?.responseMsg || 'Error loading categories' })
        })
}

const loadInstructors = () => {
    candidateStore.getActiveInstructors()
        .then((response) => {
            instructors.value = response.data.data
        })
}

const saveCandidate = async () => {
    if (!validateInstallments()) {
        return
    }

    const formData = {
        ...candidateForm.value,
        categoryId: categorySelect.value?.categoryId || candidateForm.value.categoryId,
        instructorId: instructorSelect.value?.userId || candidateForm.value.instructorId,
        availableSchedule: candidateForm.value.availableSchedule || undefined,
        installments: installments.value
            .filter(inst => inst.amount > 0)
            .map(inst => ({
                installmentNumber: inst.installmentNumber,
                amount: inst.amount,
                installmentDate: inst.installmentDate
            }))
    }

    try {
        let res
        if (props.isEdit && (props.candidateId || props.candidate?.candidate?.candidateId)) {
            const id = props.candidateId || props.candidate?.candidate?.candidateId
            res = await candidateStore.updateCandidate(id, formData, { suppressGlobalError: true })
        } else {
            res = await candidateStore.createCandidate(formData, { suppressGlobalError: true })
        }

        // A 2xx response can still carry a handled business error (Status="error").
        if (isBusinessError(res?.data)) {
            settingStore.toggleSnackbar({ status: true, msg: extractBodyMessage(res.data) || 'Kandidati nuk mund të ruhej.' })
            return
        }

        settingStore.toggleSnackbar({ status: true, msg: 'Kandidati u ruajt me sukses!' })
        emit('saved')
        closeDialog()
    } catch (error) {
        settingStore.toggleSnackbar({ status: true, msg: extractApiMessage(error, 'Kandidati nuk mund të ruhej. Kontrolloni formularin dhe provoni përsëri.') })
    }
}

const closeDialog = () => {
    emit('update:modelValue', false)
    resetForm()
}

const resetForm = () => {
    candidateForm.value = {
        serialNumber: '',
        firstName: '',
        parentName: '',
        lastName: '',
        dateOfBirth: '',
        personalNumber: '',
        phoneNumber: '',
        placeOfBirth: '',
        address: 'Prishtinë',
        registrationDate: todayForApi(),
        categoryId: null,
        instructorId: null,
        vehicleType: '',
        paymentMethod: '',
        practicalHours: null,
        totalServiceAmount: 0,
        docWithdrawalAmount: null,
        docWithdrawalDate: '',
        drivingPaymentAmount: null,
        drivingPaymentDate: '',
        availableSchedule: ''
    }
    installments.value = [
        { installmentNumber: 1, amount: 0, installmentDate: '' },
        { installmentNumber: 2, amount: 0, installmentDate: '' },
        { installmentNumber: 3, amount: 0, installmentDate: '' }
    ]
    categorySelect.value = null
    instructorSelect.value = null
    installmentError.value = ''
    installmentsDisabled.value = [false, false, false]
}

// Watch for candidate prop changes (edit mode)
watch(() => props.candidate, (newVal) => {
    if (newVal && props.isEdit) {
        const candidate = newVal.candidate
        candidateForm.value = {
            serialNumber: candidate.serialNumber || '',
            firstName: candidate.firstName || '',
            parentName: candidate.parentName || '',
            lastName: candidate.lastName || '',
            dateOfBirth: candidate.dateOfBirth || '',
            personalNumber: candidate.personalNumber || '',
            phoneNumber: candidate.phoneNumber || '',
            placeOfBirth: candidate.placeOfBirth || '',
            address: candidate.address || '',
            registrationDate: candidate.registrationDate || '',
            categoryId: candidate.categoryId,
            instructorId: candidate.instructorId,
            vehicleType: candidate.vehicleType || '',
            paymentMethod: candidate.paymentMethod || '',
            practicalHours: candidate.practicalHours,
            totalServiceAmount: candidate.totalServiceAmount || 0,
            docWithdrawalAmount: candidate.docWithdrawalAmount ?? null,
            docWithdrawalDate: candidate.docWithdrawalDate || '',
            drivingPaymentAmount: candidate.drivingPaymentAmount ?? null,
            drivingPaymentDate: candidate.drivingPaymentDate || '',
            availableSchedule: candidate.availableSchedule || ''
        }

        if (candidate.categoryName) {
            categorySelect.value = { categoryId: candidate.categoryId, categoryName: candidate.categoryName }
        }
        if (candidate.instructorName) {
            instructorSelect.value = { userId: candidate.instructorId, fullName: candidate.instructorName }
        }

        // Load installments (dates are plain strings consumed by DateInput)
        if (newVal.installments && newVal.installments.length > 0) {
            installments.value = [
                newVal.installments.find(i => i.installmentNumber === 1) || { installmentNumber: 1, amount: 0, installmentDate: '' },
                newVal.installments.find(i => i.installmentNumber === 2) || { installmentNumber: 2, amount: 0, installmentDate: '' },
                newVal.installments.find(i => i.installmentNumber === 3) || { installmentNumber: 3, amount: 0, installmentDate: '' }
            ]
            installments.value.forEach((inst) => {
                inst.amount = inst.amount || 0
                inst.installmentDate = inst.installmentDate || ''
            })
        }
        
        validateInstallments()
    }
}, { immediate: true, deep: true })

watch(() => candidateForm.value.totalServiceAmount, () => {
    validateInstallments()
})

onMounted(() => {
    loadCategories()
    loadInstructors()
})
</script>

<style scoped>
.sticky-header {
    position: sticky;
    top: 0;
    z-index: 10;
    background: #ffffff;
    padding: 16px 24px;
    border-bottom: 1px solid #e2e8f0;
    color: #1e293b;
}

.sticky-footer {
    position: sticky;
    bottom: 0;
    z-index: 10;
    background: #ffffff;
    padding: 14px 24px;
    border-top: 1px solid #e2e8f0;
}

.candidate-form-body {
    max-height: 72vh;
    overflow-y: auto;
    padding: 16px 24px 24px;
}

.form-section-title {
    font-size: 0.8125rem;
    font-weight: 600;
    text-transform: uppercase;
    letter-spacing: 0.04em;
    color: #64748b;
    margin: 24px 0 14px 0;
    padding-bottom: 8px;
    border-bottom: 1px solid #f1f5f9;
}

.form-section-title:first-child {
    margin-top: 4px;
}

.form-row {
    margin: 0 -4px;
}

/* matches what .v-col matched under Vuetify 3: columns without a breakpoint size */
.form-row :deep(.v-col:not([class*='v-col--cols-sm'], [class*='v-col--cols-md'], [class*='v-col--cols-lg'], [class*='v-col--cols-xl'], [class*='v-col--cols-xxl'])) {
    padding: 6px 10px;
}

:deep(.v-card-text) {
    padding: 16px 24px 24px;
}

:deep(.v-text-field),
:deep(.v-textarea),
:deep(.v-select) {
    margin-bottom: 0;
}

:deep(.v-row) {
    margin: 0;
}

:deep(.v-col:not([class*='v-col--cols-sm'], [class*='v-col--cols-md'], [class*='v-col--cols-lg'], [class*='v-col--cols-xl'], [class*='v-col--cols-xxl'])) {
    padding: 6px 10px;
}

@media (max-width: 600px) {
    .candidate-form-body {
        max-height: 80vh;
        padding: 14px 12px;
    }
    .sticky-header {
        padding: 12px 16px;
    }
    .sticky-footer {
        padding: 10px 16px;
    }
    .form-section-title {
        font-size: 0.75rem;
        margin: 18px 0 10px 0;
    }
    .form-row :deep(.v-col:not([class*='v-col--cols-sm'], [class*='v-col--cols-md'], [class*='v-col--cols-lg'], [class*='v-col--cols-xl'], [class*='v-col--cols-xxl'])),
    :deep(.v-col:not([class*='v-col--cols-sm'], [class*='v-col--cols-md'], [class*='v-col--cols-lg'], [class*='v-col--cols-xl'], [class*='v-col--cols-xxl'])) {
        padding: 4px 6px;
    }
}
</style>
