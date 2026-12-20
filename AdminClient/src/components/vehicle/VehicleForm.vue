<template>
    <v-card>
        <v-card-title class="d-flex justify-space-between align-center sticky-header">
            <span>{{ isEdit ? 'Ndrysho të dhënat e automjetit' : 'Regjistro automjetin' }}</span>
            <v-btn icon="mdi-close" variant="text" @click="closeDialog"></v-btn>
        </v-card-title>
        <v-divider></v-divider>
        <v-card-text class="vehicle-form-body">
            <v-form v-model="valid" ref="formRef" @submit.prevent="saveVehicle">
                <h3 class="form-section-title">Të dhënat e automjetit</h3>
                <v-row class="form-row">
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="form.plateNumber"
                            label="Numri i tabelave"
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
                            v-model="form.chassisNumber"
                            label="Numri i shasis"
                            variant="outlined"
                            density="comfortable"
                            hide-details="auto"
                            clearable
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="form.color"
                            label="Ngjyra"
                            variant="outlined"
                            density="comfortable"
                            hide-details="auto"
                            clearable
                        ></v-text-field>
                    </v-col>
                </v-row>
                <v-row class="form-row">
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="form.type"
                            label="Tipi"
                            variant="outlined"
                            density="comfortable"
                            hide-details="auto"
                            clearable
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="form.brand"
                            label="Marka"
                            variant="outlined"
                            density="comfortable"
                            hide-details="auto"
                            clearable
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            v-model="form.certificateNumber"
                            label="Numri i Atestit"
                            variant="outlined"
                            density="comfortable"
                            hide-details="auto"
                            clearable
                        ></v-text-field>
                    </v-col>
                </v-row>
                <v-row class="form-row">
                    <v-col cols="12" md="4">
                        <v-select
                            v-model="form.transmission"
                            :items="transmissionOptions"
                            item-title="label"
                            item-value="value"
                            label="Transmisioni"
                            prepend-inner-icon="mdi-car-shift-pattern"
                            variant="outlined"
                            density="comfortable"
                            hide-details="auto"
                            clearable
                        ></v-select>
                    </v-col>
                </v-row>
                <v-row class="form-row">
                    <v-col cols="12" md="4">
                        <DateInput v-model="form.registrationDate" label="Data e regjistrimit" />
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field
                            :model-value="sixMonthDatePreview"
                            label="Koha e 6 mujorit"
                            hint="Llogaritet automatikisht (Data e regjistrimit + 6 muaj)"
                            persistent-hint
                            prepend-inner-icon="mdi-calendar-clock"
                            variant="outlined"
                            density="comfortable"
                            readonly
                        ></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <DateInput v-model="form.expiryDate" label="Data e skadimit" />
                    </v-col>
                </v-row>

                <v-divider class="my-4"></v-divider>
                <div class="d-flex justify-end ga-3">
                    <v-btn variant="text" class="text-capitalize" @click="closeDialog">Anulo</v-btn>
                    <v-btn type="submit" color="primary" variant="elevated" class="text-capitalize" :loading="saving" :disabled="!valid">
                        {{ isEdit ? 'Përditëso' : 'Regjistro' }}
                    </v-btn>
                </div>
            </v-form>
        </v-card-text>
    </v-card>
</template>

<script setup>
import { useVehicleStore } from '@/store/VehicleStore';
import { useSettingStore } from '@/store/SettingStore';
import { ref, watch, computed } from 'vue';
import DateInput from '@/components/common/DateInput.vue';
import { formatDateForDisplay, parseDateInput } from '@/utils/date';

const props = defineProps({
    modelValue: Boolean,
    vehicle: { type: Object, default: null },
    vehicleId: { type: Number, default: null },
    isEdit: { type: Boolean, default: false }
});
const emit = defineEmits(['update:modelValue', 'saved']);

const vehicleStore = useVehicleStore();
const settingStore = useSettingStore();

const valid = ref(false);
const saving = ref(false);
const formRef = ref(null);

const rules = {
    required: (v) => !!v || 'This field is required',
};

// Transmission dropdown options (stored/sent as "Manual" / "Automatic").
const transmissionOptions = [
    { label: 'Manual', value: 'Manual' },
    { label: 'Automatik', value: 'Automatic' },
];

const defaultForm = () => ({
    plateNumber: '',
    chassisNumber: '',
    color: '',
    type: '',
    brand: '',
    transmission: null,
    registrationDate: '',
    expiryDate: '',
    certificateNumber: ''
});

const form = ref(defaultForm());

// Live preview of "Koha e 6 mujorit" = Registration Date + 6 calendar months.
// Display-only; the backend recomputes and stores the authoritative value on save.
// Month math clamps the day to the target month's length (matches .NET AddMonths),
// e.g. 15/01/2026 → 15/07/2026, 31/08/2026 → 28/02/2027.
const sixMonthDatePreview = computed(() => {
    const parsed = parseDateInput(formatDateForDisplay(form.value.registrationDate));
    if (!parsed) return '';
    const targetMonthIndex = (parsed.month - 1) + 6;
    const targetYear = parsed.year + Math.floor(targetMonthIndex / 12);
    const targetMonth = ((targetMonthIndex % 12) + 12) % 12; // 0-based
    const lastDay = new Date(targetYear, targetMonth + 1, 0).getDate();
    const day = Math.min(parsed.day, lastDay);
    const dd = String(day).padStart(2, '0');
    const mm = String(targetMonth + 1).padStart(2, '0');
    return `${dd}/${mm}/${targetYear}`;
});

const closeDialog = () => {
    emit('update:modelValue', false);
};

const saveVehicle = async () => {
    if (!valid.value) return;
    saving.value = true;
    try {
        let response;
        if (props.isEdit && props.vehicleId) {
            response = await vehicleStore.updateVehicle(props.vehicleId, form.value);
        } else {
            response = await vehicleStore.createVehicle(form.value);
        }
        const body = response?.data;
        if (body && body.status === 'error') {
            settingStore.toggleSnackbar({ status: true, msg: body.responseMsg || 'Error saving vehicle' });
            return;
        }
        settingStore.toggleSnackbar({ status: true, msg: body?.responseMsg || 'Vehicle saved successfully' });
        emit('saved');
        closeDialog();
    } catch (err) {
        settingStore.toggleSnackbar({ status: true, msg: err?.response?.data?.responseMsg || 'Error saving vehicle' });
    } finally {
        saving.value = false;
    }
};

// Populate form when editing
watch(() => props.vehicle, (val) => {
    if (val && props.isEdit) {
        form.value = {
            plateNumber: val.plateNumber || '',
            chassisNumber: val.chassisNumber || '',
            color: val.color || '',
            type: val.type || '',
            brand: val.brand || '',
            transmission: val.transmission || null,
            registrationDate: val.registrationDate || '',
            expiryDate: val.expiryDate || '',
            certificateNumber: val.certificateNumber || ''
        };
    } else {
        form.value = defaultForm();
    }
}, { immediate: true });
</script>

<style scoped>
.sticky-header {
    position: sticky;
    top: 0;
    background: rgb(var(--v-theme-surface));
    z-index: 1;
}
.vehicle-form-body {
    padding: 24px;
}
.form-section-title {
    font-size: 15px;
    font-weight: 600;
    color: #424242;
    margin-bottom: 16px;
}
.form-row {
    margin-bottom: 4px;
}
</style>
