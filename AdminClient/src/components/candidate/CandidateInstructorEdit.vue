<template>
    <v-card>
        <v-card-title class="d-flex justify-space-between align-center sticky-header">
            <span>Ndrysho kandidatin – Orët praktike</span>
            <v-btn icon="mdi-close" variant="text" @click="closeDialog"></v-btn>
        </v-card-title>
        <v-divider></v-divider>
        <v-card-text class="pa-4">
            <template v-if="detailsLoading">
                <v-progress-linear indeterminate></v-progress-linear>
            </template>
            <template v-else-if="candidate">
                <!-- Read-only candidate info -->
                <h3 class="text-subtitle-1 font-weight-medium mb-3">Informatat e kandidatit (vetëm për lexim)</h3>
                <v-row density="compact">
                    <v-col cols="12" md="4">
                        <v-text-field :model-value="candidate.serialNumber" label="Nr. Rendor" variant="outlined" density="compact" readonly hide-details></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field :model-value="candidate.firstName" label="Emri" variant="outlined" density="compact" readonly hide-details></v-text-field>
                    </v-col>
                    <v-col v-if="!isAdditionalLessonMode" cols="12" md="4">
                        <v-text-field :model-value="candidate.parentName" label="Emri i prindit" variant="outlined" density="compact" readonly hide-details></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field :model-value="candidate.lastName" label="Mbiemri" variant="outlined" density="compact" readonly hide-details></v-text-field>
                    </v-col>
                    <v-col v-if="!isAdditionalLessonMode" cols="12" md="4">
                        <v-text-field :model-value="formatDateForDisplay(candidate.dateOfBirth)" label="Data e lindjes" variant="outlined" density="compact" readonly hide-details></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field :model-value="candidate.phoneNumber" label="Numri i telefonit" variant="outlined" density="compact" readonly hide-details></v-text-field>
                    </v-col>
                    <v-col v-if="!isAdditionalLessonMode" cols="12" md="4">
                        <v-text-field :model-value="candidate.address" label="Komuna" variant="outlined" density="compact" readonly hide-details></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field :model-value="candidate.categoryName" label="Kategoria" variant="outlined" density="compact" readonly hide-details></v-text-field>
                    </v-col>
                    <v-col cols="12" md="4">
                        <v-text-field :model-value="vehicleTypeLabel(candidate.vehicleType)" label="Lloji i vetures" variant="outlined" density="compact" readonly hide-details></v-text-field>
                    </v-col>
                </v-row>
                <v-chip v-if="isAdditionalLessonMode" color="info" variant="tonal" size="small" class="mt-2 mb-2">Orë Shtesë</v-chip>

                <!-- Practical Lessons table with Nr. Rendor -->
                <v-divider class="my-4"></v-divider>
                <h3 class="text-subtitle-1 font-weight-medium mb-3">
                    Orët praktike
                    <span class="text-caption text-medium-emphasis ml-2">({{ sortedLessons.length }} të regjistruara)</span>
                </h3>
                <v-table density="comfortable" class="elevation-1 rounded">
                    <thead>
                        <tr>
                            <th class="text-left">Nr. Rendor</th>
                            <th class="text-left">Data</th>
                            <th class="text-left">Fillimi</th>
                            <th class="text-left">Mbarimi</th>
                            <th class="text-left">Vetura</th>
                            <th class="text-left">Instruktori</th>
                            <th class="text-left">Statusi</th>
                            <th class="text-left">Veprimet</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="(lesson, index) in sortedLessons" :key="lesson.practicalLessonId || index"
                            :class="{ 'cancelled-row': lesson.status === 'Cancelled' }">
                            <td>{{ index + 1 }}</td>
                            <td>{{ formatDateForDisplay(lesson.lessonDate) }}</td>
                            <td>{{ lesson.time }}</td>
                            <td>{{ lesson.endTime || calcEndTime(lesson.time) }}</td>
                            <td>{{ lesson.vehicle || '–' }}</td>
                            <td>{{ lesson.instructorName || '–' }}</td>
                            <td>
                                <v-chip v-if="lesson.status === 'Cancelled'" color="error" size="x-small" variant="tonal">
                                    Anuluar
                                    <v-tooltip activator="parent" location="top" v-if="lesson.cancellationReason">{{ lesson.cancellationReason }}</v-tooltip>
                                </v-chip>
                                <v-chip v-else color="success" size="x-small" variant="tonal">Aktive</v-chip>
                            </td>
                            <td>
                                <v-btn rounded="lg" v-if="lesson.status !== 'Cancelled' && !isLessonInPast(lesson)" icon variant="tonal" color="error" size="36"
                                    @click="openCancelDialog(lesson)">
                                    <v-icon size="20">mdi-cancel</v-icon>
                                    <v-tooltip activator="parent" location="top">Anulo orën</v-tooltip>
                                </v-btn>
                                <v-icon v-else-if="lesson.status !== 'Cancelled'" size="16" color="grey" class="ml-1">mdi-lock-outline</v-icon>
                                <span v-else class="text-medium-emphasis text-caption">–</span>
                            </td>
                        </tr>
                        <tr v-if="!sortedLessons.length">
                            <td colspan="8" class="text-center text-medium-emphasis py-4">Nuk ka orë praktike</td>
                        </tr>
                    </tbody>
                </v-table>

                <!-- Cancel Lesson Dialog -->
                <v-dialog v-model="cancelDialog" max-width="450">
                    <v-card rounded="lg">
                        <v-card-title class="pa-4">Anulo orën praktike</v-card-title>
                        <v-divider></v-divider>
                        <v-card-text class="pa-4">
                            <v-alert type="warning" density="compact" variant="tonal" class="mb-3">
                                Ora do të anulohet dhe do t'i kthehet kandidatit.
                            </v-alert>
                            <v-textarea v-model="cancelReason" label="Arsyeja e anulimit *" variant="outlined"
                                density="compact" rows="3" :rules="[v => !!v || 'Arsyeja eshte e detyrueshme']"
                                auto-grow></v-textarea>
                            <v-alert v-if="cancelError" type="error" density="compact" class="mt-2" closable
                                @click:close="cancelError = ''">{{ cancelError }}</v-alert>
                        </v-card-text>
                        <v-card-actions class="pa-4">
                            <v-spacer></v-spacer>
                            <v-btn variant="outlined" @click="cancelDialog = false">Mbyll</v-btn>
                            <v-btn color="error" variant="elevated" :loading="cancelling" :disabled="!cancelReason"
                                @click="confirmCancel">Anulo orën</v-btn>
                        </v-card-actions>
                    </v-card>
                </v-dialog>

                <!-- Add Practical Lesson form -->
                <div class="mt-4">
                    <h4 class="text-body-2 font-weight-medium mb-2">Shto orë praktike</h4>
                    <v-row class="align-center" density="compact">
                        <v-col cols="12" md="3">
                            <DateInput v-model="newLessonDate" label="Data" hide-details density="compact" />
                        </v-col>
                        <v-col cols="12" md="2">
                            <v-select
                                v-model="newLessonTime"
                                :items="timeSlots"
                                label="Ora e fillimit"
                                variant="outlined"
                                density="compact"
                                hide-details
                                clearable
                            ></v-select>
                        </v-col>
                        <v-col cols="12" md="2">
                            <v-text-field
                                :model-value="computedEndTime"
                                label="Ora e mbarimit"
                                variant="outlined"
                                density="compact"
                                hide-details
                                readonly
                                disabled
                            ></v-text-field>
                        </v-col>
                        <v-col cols="12" md="3">
                            <v-select
                                v-model="newLessonVehicle"
                                :items="lessonVehicles"
                                item-title="label"
                                item-value="plateNumber"
                                label="Vetura"
                                variant="outlined"
                                density="compact"
                                hide-details
                                clearable
                            ></v-select>
                        </v-col>
                        <v-col cols="12" md="2">
                            <v-btn color="primary" variant="elevated" :loading="addingLesson" :disabled="!canSubmit" @click="addLesson">
                                Shto orë praktike
                            </v-btn>
                        </v-col>
                    </v-row>
                    <v-alert v-if="addError" type="error" density="compact" class="mt-2" closable @click:close="addError = ''">{{ addError }}</v-alert>
                </div>
            </template>
            <v-alert v-else-if="loadError" type="error" density="compact">{{ loadError }}</v-alert>
        </v-card-text>
        <v-divider></v-divider>
        <v-card-actions class="pa-4">
            <v-spacer></v-spacer>
            <v-btn variant="outlined" text="Mbyll" color="primary" class="text-capitalize" @click="closeDialog"></v-btn>
        </v-card-actions>
    </v-card>
</template>

<script setup>
import { useCandidateStore } from '@/store/CandidateStore';
import { useSettingStore } from '@/store/SettingStore';
import { ref, computed, watch, onMounted } from 'vue';
import DateInput from '@/components/common/DateInput.vue';
import { formatDateForDisplay, parseDateInput } from '@/utils/date';
import { vehicleTypeLabel } from '@/utils/labels';

const props = defineProps({
    candidateId: { type: Number, default: null },
    additionalLessonId: { type: Number, default: null }
});

const emit = defineEmits(['close', 'saved']);

const candidateStore = useCandidateStore();
const settingStore = useSettingStore();

const isAdditionalLessonMode = computed(() => !!props.additionalLessonId);

const candidate = ref(null);
const practicalLessons = ref([]);
const detailsLoading = ref(false);
const loadError = ref('');
const addError = ref('');
const newLessonDate = ref('');
const newLessonTime = ref(null);
const newLessonVehicle = ref(null);
const addingLesson = ref(false);
const lessonVehicles = ref([]);

// 15-minute interval time slots from 07:00 to 20:00
const timeSlots = (() => {
    const slots = [];
    for (let h = 7; h <= 20; h++) {
        for (let m = 0; m < 60; m += 15) {
            if (h === 20 && m > 0) break;
            slots.push(`${String(h).padStart(2, '0')}:${String(m).padStart(2, '0')}`);
        }
    }
    return slots;
})();

const computedEndTime = computed(() => calcEndTime(newLessonTime.value));

function calcEndTime(startTime) {
    if (!startTime) return '';
    const parts = startTime.split(':');
    if (parts.length !== 2) return '';
    const h = parseInt(parts[0], 10);
    const m = parseInt(parts[1], 10);
    const totalMin = h * 60 + m + 45;
    return `${String(Math.floor(totalMin / 60)).padStart(2, '0')}:${String(totalMin % 60).padStart(2, '0')}`;
}

const canSubmit = computed(() => !!newLessonDate.value && !!newLessonTime.value);

function isLessonInPast(lesson) {
    const parsed = parseDateInput(formatDateForDisplay(lesson.lessonDate || lesson.date));
    if (!parsed) return false;
    const lessonDate = new Date(parsed.year, parsed.month - 1, parsed.day);
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    return lessonDate < today;
}

// Cancel lesson
const cancelDialog = ref(false);
const cancelReason = ref('');
const cancelError = ref('');
const cancelling = ref(false);
const cancellingLessonId = ref(null);

function openCancelDialog(lesson) {
    cancellingLessonId.value = lesson.practicalLessonId;
    cancelReason.value = '';
    cancelError.value = '';
    cancelDialog.value = true;
}

async function confirmCancel() {
    if (!cancelReason.value || !cancellingLessonId.value) return;
    cancelling.value = true;
    cancelError.value = '';
    try {
        const res = await candidateStore.cancelPracticalLesson(cancellingLessonId.value, { reason: cancelReason.value });
        const body = res?.data;
        if (body && body.status === 'error') {
            cancelError.value = body.responseMsg || 'Gabim gjatë anulimit';
            return;
        }
        settingStore.toggleSnackbar({ status: true, msg: 'Ora u anulua me sukses' });
        cancelDialog.value = false;
        loadDetails();
        emit('saved');
    } catch (err) {
        cancelError.value = err?.response?.data?.responseMsg || 'Gabim gjatë anulimit';
    } finally {
        cancelling.value = false;
    }
}

const sortedLessons = computed(() => {
    const list = practicalLessons.value || [];
    return [...list].sort((a, b) => {
        const dA = (a.lessonDate || '').split('.').reverse().join('');
        const dB = (b.lessonDate || '').split('.').reverse().join('');
        if (dA !== dB) return dA.localeCompare(dB);
        return (a.time || '').localeCompare(b.time || '');
    });
});

const loadDetails = () => {
    loadError.value = '';
    detailsLoading.value = true;

    const promise = isAdditionalLessonMode.value
        ? candidateStore.getAdditionalLessonDetails(props.additionalLessonId)
        : candidateStore.getCandidateDetails(props.candidateId);

    promise
        .then((response) => {
            candidate.value = response.data?.candidate ?? null;
            practicalLessons.value = response.data?.practicalLessons ?? [];
        })
        .catch(() => {
            loadError.value = 'Kandidati nuk mund të ngarkohej. Mund të ndryshoni vetëm kandidatët që ju janë caktuar.';
        })
        .finally(() => {
            detailsLoading.value = false;
        });
};

const loadLessonVehicles = () => {
    candidateStore.getLessonVehicles()
        .then((response) => {
            const raw = response?.data?.data;
            if (Array.isArray(raw) && raw.length > 0 && typeof raw[0] === 'object') {
                lessonVehicles.value = raw;
            } else {
                lessonVehicles.value = [];
            }
        })
        .catch(() => {
            lessonVehicles.value = [];
        });
};

const addLesson = async () => {
    addError.value = '';
    const dateStr = newLessonDate.value;
    if (!dateStr || !newLessonTime.value) {
        addError.value = 'Data dhe ora e fillimit janë të detyrueshme';
        return;
    }
    addingLesson.value = true;
    try {
        const payload = {
            lessonDate: dateStr,
            time: newLessonTime.value,
            vehicle: newLessonVehicle.value || null
        };

        if (isAdditionalLessonMode.value) {
            payload.additionalLessonId = props.additionalLessonId;
            payload.candidateId = null;
        } else {
            payload.candidateId = props.candidateId;
            payload.additionalLessonId = null;
        }

        const response = await candidateStore.addPracticalLesson(payload);

        const body = response?.data;
        if (body && body.status === 'error') {
            addError.value = body.responseMsg || 'Ruajtja e orës dështoi';
            return;
        }

        settingStore.toggleSnackbar({ status: true, msg: 'Ora u shtua me sukses' });
        newLessonDate.value = '';
        newLessonTime.value = null;
        newLessonVehicle.value = null;
        loadDetails();
        emit('saved');
    } catch (err) {
        const msg = err?.response?.data?.responseMsg || err?.response?.data?.ResponseMsg || err?.message || 'Gabim gjatë shtimit të orës';
        addError.value = msg;
    } finally {
        addingLesson.value = false;
    }
};

const closeDialog = () => emit('close');

const activeId = computed(() => props.additionalLessonId || props.candidateId);

watch(activeId, () => {
    if (activeId.value) {
        loadDetails();
        loadLessonVehicles();
    }
}, { immediate: true });

onMounted(() => {
    if (activeId.value) {
        loadDetails();
        loadLessonVehicles();
    }
});
</script>

<style scoped>
.sticky-header {
    position: sticky;
    top: 0;
    background: rgb(var(--v-theme-surface));
    z-index: 1;
}
.cancelled-row {
    opacity: 0.6;
    text-decoration: line-through;
    background: rgba(239, 68, 68, 0.04);
}
</style>
