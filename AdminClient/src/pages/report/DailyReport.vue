<template>
    <div class="page-container">
        <div class="page-header mb-4">
            <div class="page-title">Raporti Ditor</div>
        </div>
        <!-- ─── Stats Cards — horizontally scrollable on mobile ─── -->
        <div class="stats-scroll-wrap mb-4">
            <div class="stats-scroll">
                <v-card class="stat-card" elevation="1" rounded="lg">
                    <v-card-text class="d-flex align-center ga-3">
                        <v-avatar color="primary" size="44">
                            <v-icon icon="mdi-calendar-today" color="white" size="22"></v-icon>
                        </v-avatar>
                        <div>
                            <div class="text-h6 font-weight-bold">{{ selectedDateDisplay }}</div>
                            <div class="text-caption text-medium-emphasis">Data e zgjedhur</div>
                        </div>
                    </v-card-text>
                </v-card>

                <v-card class="stat-card" elevation="1" rounded="lg">
                    <v-card-text class="d-flex align-center ga-3">
                        <v-avatar color="success" size="44">
                            <v-icon icon="mdi-cash-plus" color="white" size="22"></v-icon>
                        </v-avatar>
                        <div>
                            <div class="text-h6 font-weight-bold">{{ formatCurrency(totals.incomeTotal) }}</div>
                            <div class="text-caption text-medium-emphasis">Hyrjet</div>
                        </div>
                    </v-card-text>
                </v-card>

                <v-card class="stat-card" elevation="1" rounded="lg">
                    <v-card-text class="d-flex align-center ga-3">
                        <v-avatar color="error" size="44">
                            <v-icon icon="mdi-cash-minus" color="white" size="22"></v-icon>
                        </v-avatar>
                        <div>
                            <div class="text-h6 font-weight-bold">{{ formatCurrency(totals.expenseTotal) }}</div>
                            <div class="text-caption text-medium-emphasis">Daljet</div>
                        </div>
                    </v-card-text>
                </v-card>

                <v-card class="stat-card" elevation="1" rounded="lg">
                    <v-card-text class="d-flex align-center ga-3">
                        <v-avatar :color="totals.balance >= 0 ? 'info' : 'warning'" size="44">
                            <v-icon icon="mdi-scale-balance" color="white" size="22"></v-icon>
                        </v-avatar>
                        <div>
                            <div class="text-h6 font-weight-bold">{{ formatCurrency(totals.balance) }}</div>
                            <div class="text-caption text-medium-emphasis">Balanca</div>
                        </div>
                    </v-card-text>
                </v-card>
            </div>
        </div>

        <!-- ─── Filters Row ─── -->
        <v-card elevation="1" rounded="lg" class="mb-4">
            <v-card-text>
                <v-row class="align-center" density="compact">
                    <!-- Date picker -->
                    <v-col cols="12" sm="2">
                        <DateInput v-model="selectedDateStr" label="Data" hide-details density="compact"
                            @update:model-value="onFilterDate" />
                    </v-col>
                    <!-- Month -->
                    <v-col cols="6" sm="2">
                        <v-select v-model="filterMonth" :items="monthOptions" label="Muaji" variant="outlined"
                            density="compact" hide-details clearable></v-select>
                    </v-col>
                    <!-- Year -->
                    <v-col cols="6" sm="2">
                        <v-select v-model="filterYear" :items="yearOptions" label="Viti" variant="outlined"
                            density="compact" hide-details clearable></v-select>
                    </v-col>
                    <!-- Search -->
                    <v-col cols="12" sm="3">
                        <v-text-field v-model="searchText" label="Kërko (Emri, Përshkrimi)" prepend-inner-icon="mdi-magnify"
                            variant="outlined" density="compact" hide-details clearable
                            @keyup.enter="loadEntries"></v-text-field>
                    </v-col>
                    <!-- Apply -->
                    <v-col cols="12" sm="3" class="d-flex ga-2 align-center">
                        <v-btn color="primary" variant="elevated" @click="loadEntries" prepend-icon="mdi-filter">
                            Filtro
                        </v-btn>
                        <!-- Day status -->
                        <v-chip :color="dayStatus === 'Closed' ? 'error' : 'success'" variant="tonal" size="small" class="ml-2">
                            <v-icon start :icon="dayStatus === 'Closed' ? 'mdi-lock' : 'mdi-lock-open'" size="14"></v-icon>
                            {{ dayStatus === 'Closed' ? 'Mbyllur' : 'Hapur' }}
                        </v-chip>
                        <v-btn v-if="selectedDateDisplay" :color="dayStatus === 'Closed' ? 'success' : 'warning'" variant="outlined"
                            @click="toggleDayStatus" :prepend-icon="dayStatus === 'Closed' ? 'mdi-lock-open-variant' : 'mdi-lock'">
                            {{ dayStatus === 'Closed' ? 'Rihap' : 'Mbyll' }}
                        </v-btn>
                    </v-col>
                </v-row>
            </v-card-text>
        </v-card>

        <!-- ─── Tabs: Income / Expenses ─── -->
        <v-card elevation="1" rounded="lg">
            <v-tabs v-model="activeTab" color="primary" grow>
                <v-tab value="Income">
                    <v-icon start icon="mdi-cash-plus"></v-icon>
                    Hyrjet
                    <v-chip size="x-small" color="success" variant="tonal" class="ml-2">{{ incomeEntries.length }}</v-chip>
                </v-tab>
                <v-tab value="Expense">
                    <v-icon start icon="mdi-cash-minus"></v-icon>
                    Daljet
                    <v-chip size="x-small" color="error" variant="tonal" class="ml-2">{{ expenseEntries.length }}</v-chip>
                </v-tab>
            </v-tabs>
            <v-divider></v-divider>

            <!-- Add entry button -->
            <div class="d-flex align-center justify-end pa-3 ga-2">
                <v-btn color="primary" variant="elevated" prepend-icon="mdi-plus"
                    @click="openCreateDialog" :disabled="dayStatus === 'Closed' && !!selectedDateDisplay">
                    Regjistro hyrje
                </v-btn>
                <v-btn color="success" variant="outlined" prepend-icon="mdi-file-excel" @click="exportExcel">
                    Excel
                </v-btn>
                <v-btn color="error" variant="outlined" prepend-icon="mdi-file-pdf-box" @click="exportPdf">
                    PDF
                </v-btn>
            </div>

            <!-- Income Tab -->
            <v-window v-model="activeTab">
                <v-window-item value="Income">
                    <v-data-table :headers="tableHeaders" :items="incomeEntries" :loading="loading"
                        class="ledger-table" density="comfortable" items-per-page="50"
                        :items-per-page-options="[25, 50, 100, -1]" hover>
                        <template v-slot:item.serialNumber="{ item }">
                            <span class="font-weight-bold">{{ item.serialNumber }}</span>
                        </template>
                        <template v-slot:item.amount="{ item }">
                            <span :class="item.amount < 0 ? 'text-error' : 'text-success'" class="font-weight-bold">
                                {{ formatCurrency(item.amount) }}
                            </span>
                        </template>
                        <template v-slot:item.sourceType="{ item }">
                            <v-chip size="x-small" :color="sourceColor(item.sourceType)" variant="tonal">
                                {{ sourceLabel(item.sourceType) }}
                            </v-chip>
                        </template>
                        <template v-slot:item.actions="{ item }">
                            <div class="d-flex align-center ga-1">
                                <v-btn rounded="lg" v-if="!item.reversalOfEntryId && item.sourceType !== 'Reversal'"
                                    icon variant="tonal" size="36" color="warning"
                                    @click="openReverseDialog(item)" :disabled="dayStatus === 'Closed' && !!selectedDateDisplay">
                                    <v-icon size="20">mdi-undo-variant</v-icon>
                                    <v-tooltip activator="parent" location="top">E kthyer</v-tooltip>
                                </v-btn>
                                <v-chip v-if="item.reversalOfEntryId" size="x-small" color="warning" variant="tonal">
                                    E kthyer
                                </v-chip>
                            </div>
                        </template>
                    </v-data-table>
                </v-window-item>

                <!-- Expenses Tab -->
                <v-window-item value="Expense">
                    <v-data-table :headers="tableHeaders" :items="expenseEntries" :loading="loading"
                        class="ledger-table" density="comfortable" items-per-page="50"
                        :items-per-page-options="[25, 50, 100, -1]" hover>
                        <template v-slot:item.serialNumber="{ item }">
                            <span class="font-weight-bold">{{ item.serialNumber }}</span>
                        </template>
                        <template v-slot:item.amount="{ item }">
                            <span :class="item.amount < 0 ? 'text-success' : 'text-error'" class="font-weight-bold">
                                {{ formatCurrency(item.amount) }}
                            </span>
                        </template>
                        <template v-slot:item.sourceType="{ item }">
                            <v-chip size="x-small" :color="sourceColor(item.sourceType)" variant="tonal">
                                {{ sourceLabel(item.sourceType) }}
                            </v-chip>
                        </template>
                        <template v-slot:item.actions="{ item }">
                            <div class="d-flex align-center ga-1">
                                <v-btn rounded="lg" v-if="!item.reversalOfEntryId && item.sourceType !== 'Reversal'"
                                    icon variant="tonal" size="36" color="warning"
                                    @click="openReverseDialog(item)" :disabled="dayStatus === 'Closed' && !!selectedDateDisplay">
                                    <v-icon size="20">mdi-undo-variant</v-icon>
                                    <v-tooltip activator="parent" location="top">E kthyer</v-tooltip>
                                </v-btn>
                                <v-chip v-if="item.reversalOfEntryId" size="x-small" color="warning" variant="tonal">
                                    E kthyer
                                </v-chip>
                            </div>
                        </template>
                    </v-data-table>
                </v-window-item>
            </v-window>
        </v-card>

        <!-- ─── Create Entry Dialog ─── -->
        <v-dialog v-model="createDialog" max-width="600" scrollable>
            <v-card rounded="lg">
                <v-card-title class="d-flex align-center ga-2 pa-4">
                    <v-icon icon="mdi-plus-circle" color="primary"></v-icon>
                    <span>Regjistro {{ activeTab === 'Income' ? 'hyrje' : 'dalje' }}</span>
                </v-card-title>
                <v-divider></v-divider>
                <v-card-text class="pa-5">
                    <v-alert v-if="formError" type="error" variant="tonal" density="compact" class="mb-4">{{ formError }}</v-alert>
                    <v-row density="compact">
                        <v-col cols="12" sm="6">
                            <DateInput v-model="formDate" label="Data" density="compact" />
                        </v-col>
                        <v-col cols="12" sm="6">
                            <v-text-field v-model="formFullName" label="Emri i plotë" variant="outlined"
                                density="compact" prepend-inner-icon="mdi-account"></v-text-field>
                        </v-col>
                        <v-col cols="12" sm="6">
                            <v-text-field v-model.number="formAmount" label="Shuma" type="number"
                                variant="outlined" density="compact" prepend-inner-icon="mdi-cash"
                                min="0.01" step="0.01"></v-text-field>
                        </v-col>
                        <v-col cols="12" sm="6">
                            <v-select v-model="formEntryType"
                                :items="[{ title: 'Hyrje', value: 'Income' }, { title: 'Dalje', value: 'Expense' }]"
                                item-title="title" item-value="value" label="Lloji"
                                variant="outlined" density="compact" prepend-inner-icon="mdi-tag"></v-select>
                        </v-col>
                        <v-col cols="12">
                            <v-text-field v-model="formDescription" label="Përshkrimi" variant="outlined"
                                density="compact" prepend-inner-icon="mdi-text"></v-text-field>
                        </v-col>
                    </v-row>
                </v-card-text>
                <v-card-actions class="pa-4">
                    <v-spacer></v-spacer>
                    <v-btn variant="outlined" @click="createDialog = false">Anulo</v-btn>
                    <v-btn color="primary" variant="elevated" :loading="saving" @click="saveEntry">Ruaj</v-btn>
                </v-card-actions>
            </v-card>
        </v-dialog>

        <!-- ─── Reverse Entry Dialog ─── -->
        <v-dialog v-model="reverseDialog" max-width="500">
            <v-card rounded="lg">
                <v-card-title class="d-flex align-center ga-2 pa-4">
                    <v-icon icon="mdi-undo-variant" color="warning"></v-icon>
                    <span>E kthyer #{{ reverseTarget?.serialNumber }}</span>
                </v-card-title>
                <v-divider></v-divider>
                <v-card-text class="pa-5">
                    <v-alert type="warning" variant="tonal" density="compact" class="mb-4">
                        Do të krijohet një regjistrim rikthimi me shumë negative. Regjistrimi origjinal NUK do të fshihet.
                    </v-alert>
                    <div class="mb-3">
                        <div class="text-body-2 text-medium-emphasis">Regjistrimi origjinal</div>
                        <div class="font-weight-medium">{{ reverseTarget?.fullName }} — {{ formatCurrency(reverseTarget?.amount) }}</div>
                        <div class="text-body-2">{{ reverseTarget?.description }}</div>
                    </div>
                    <v-text-field v-model="reverseReason" label="Arsyeja e rikthimit (opsionale)" variant="outlined"
                        density="compact" prepend-inner-icon="mdi-text"></v-text-field>
                </v-card-text>
                <v-card-actions class="pa-4">
                    <v-spacer></v-spacer>
                    <v-btn variant="outlined" @click="reverseDialog = false">Anulo</v-btn>
                    <v-btn color="warning" variant="elevated" :loading="reversing" @click="doReverse">Konfirmo rikthimin</v-btn>
                </v-card-actions>
            </v-card>
        </v-dialog>
    </div>
</template>

<script setup>
import { useDailyReportStore } from '@/store/DailyReportStore';
import { useSettingStore } from '@/store/SettingStore';
import { storeToRefs } from 'pinia';
import { ref, computed, onMounted } from 'vue';
import jsPDF from 'jspdf';
import autoTable from 'jspdf-autotable';
import DateInput from '@/components/common/DateInput.vue';
import { formatDateForDisplay, todayForApi } from '@/utils/date';

const store = useDailyReportStore();
const settingStore = useSettingStore();
const { loading } = storeToRefs(store);

// ─── Date handling ───
const selectedDateStr = ref(todayForApi());
const selectedDateDisplay = computed(() => formatDateForDisplay(selectedDateStr.value));

function onFilterDate() {
    if (selectedDateStr.value) {
        filterMonth.value = null;
        filterYear.value = null;
    }
    loadEntries();
    loadDayStatus();
}

function formatCurrency(v) {
    if (v == null || isNaN(v)) return '0.00';
    return Number(v).toFixed(2);
}

// ─── Filters ───
const filterMonth = ref(null);
const filterYear = ref(null);
const searchText = ref('');
const activeTab = ref('Income');

const monthOptions = [
    { title: 'Janar', value: 1 }, { title: 'Shkurt', value: 2 }, { title: 'Mars', value: 3 },
    { title: 'Prill', value: 4 }, { title: 'Maj', value: 5 }, { title: 'Qershor', value: 6 },
    { title: 'Korrik', value: 7 }, { title: 'Gusht', value: 8 }, { title: 'Shtator', value: 9 },
    { title: 'Tetor', value: 10 }, { title: 'Nëntor', value: 11 }, { title: 'Dhjetor', value: 12 }
];

const currentYear = new Date().getFullYear();
const yearOptions = Array.from({ length: 5 }, (_, i) => currentYear - 2 + i);

// ─── Data ───
const allEntries = ref([]);
const totals = ref({ incomeTotal: 0, expenseTotal: 0, balance: 0 });
const dayStatus = ref('Open');

const incomeEntries = computed(() => allEntries.value.filter(e => e.entryType === 'Income'));
const expenseEntries = computed(() => allEntries.value.filter(e => e.entryType === 'Expense'));

const tableHeaders = [
    { title: '#', key: 'serialNumber', width: '60px' },
    { title: 'Data', key: 'entryDate', width: '110px' },
    { title: 'Emri i plotë', key: 'fullName' },
    { title: 'Shuma', key: 'amount', width: '120px' },
    { title: 'Përshkrimi', key: 'description' },
    { title: 'Burimi', key: 'sourceType', width: '130px' },
    { title: 'Veprimet', key: 'actions', sortable: false, width: '100px' },
];

function loadEntries() {
    const date = selectedDateStr.value || null;
    const month = filterMonth.value || null;
    const year = filterYear.value || null;
    const search = searchText.value || null;

    store.getEntries(date, month, year, null, search)
        .then((res) => {
            const d = res?.data;
            allEntries.value = (d?.data || []).map(e => ({
                ...e,
                entryDate: formatDateForDisplay(e.entryDate ?? e.EntryDate ?? ''),
            }));
            totals.value = {
                incomeTotal: d?.incomeTotal ?? 0,
                expenseTotal: d?.expenseTotal ?? 0,
                balance: d?.balance ?? 0,
            };
        })
        .catch(() => {
            allEntries.value = [];
            totals.value = { incomeTotal: 0, expenseTotal: 0, balance: 0 };
        });
}

function loadDayStatus() {
    if (!selectedDateStr.value) {
        dayStatus.value = 'Open';
        return;
    }
    store.getDayStatus(selectedDateStr.value)
        .then((res) => {
            dayStatus.value = res?.data?.status || 'Open';
        })
        .catch(() => { dayStatus.value = 'Open'; });
}

function toggleDayStatus() {
    if (!selectedDateStr.value) return;
    store.toggleDayStatus(selectedDateStr.value)
        .then((res) => {
            dayStatus.value = res?.data?.dayStatus || 'Open';
            settingStore.toggleSnackbar({ status: true, msg: res?.data?.responseMsg || 'Statusi u perditesua.' });
        })
        .catch((err) => {
            settingStore.toggleSnackbar({ status: true, msg: err?.response?.data?.responseMsg || 'Gabim gjate ndryshimit te statusit.' });
        });
}

// ─── Source helpers ───
function sourceColor(type) {
    if (type === 'CandidateInstallment') return 'primary';
    if (type === 'DrivingSession') return 'orange';
    if (type === 'Reversal') return 'warning';
    return 'grey';
}

function sourceLabel(type) {
    if (type === 'CandidateInstallment') return 'Kandidati';
    if (type === 'DrivingSession') return 'Vozitje';
    if (type === 'Reversal') return 'Rikthim';
    return 'Manuale';
}

// ─── Create Entry Dialog ───
const createDialog = ref(false);
const formDate = ref('');
const formFullName = ref('');
const formAmount = ref(0);
const formEntryType = ref('Income');
const formDescription = ref('');
const formError = ref('');
const saving = ref(false);

function openCreateDialog() {
    formDate.value = selectedDateStr.value || todayForApi();
    formFullName.value = '';
    formAmount.value = 0;
    formEntryType.value = activeTab.value;
    formDescription.value = '';
    formError.value = '';
    createDialog.value = true;
}

function saveEntry() {
    formError.value = '';
    if (!formDate.value || !formFullName.value || !formAmount.value || !formDescription.value) {
        formError.value = 'Të gjitha fushat janë të detyrueshme.';
        return;
    }
    saving.value = true;
    store.createEntry({
        entryDate: formDate.value,
        entryType: formEntryType.value,
        fullName: formFullName.value,
        amount: formAmount.value,
        description: formDescription.value,
    })
        .then((res) => {
            saving.value = false;
            if (res?.data?.status === 'success') {
                createDialog.value = false;
                settingStore.toggleSnackbar({ status: true, msg: res.data.responseMsg || 'Hyrja u krijua.' });
                loadEntries();
            } else {
                formError.value = res?.data?.responseMsg || 'Regjistrimi dështoi.';
            }
        })
        .catch((err) => {
            saving.value = false;
            formError.value = err?.response?.data?.responseMsg || 'Regjistrimi dështoi.';
        });
}

// ─── Reverse Entry Dialog ───
const reverseDialog = ref(false);
const reverseTarget = ref(null);
const reverseReason = ref('');
const reversing = ref(false);

function openReverseDialog(item) {
    reverseTarget.value = item;
    reverseReason.value = '';
    reverseDialog.value = true;
}

function doReverse() {
    if (!reverseTarget.value) return;
    reversing.value = true;
    store.reverseEntry({
        originalEntryId: reverseTarget.value.dailyReportEntryId,
        reason: reverseReason.value || null,
    })
        .then((res) => {
            reversing.value = false;
            if (res?.data?.status === 'success') {
                reverseDialog.value = false;
                settingStore.toggleSnackbar({ status: true, msg: res.data.responseMsg || 'Rikthimi u krijua.' });
                loadEntries();
            } else {
                settingStore.toggleSnackbar({ status: true, msg: res?.data?.responseMsg || 'Rikthimi deshtoi.' });
            }
        })
        .catch((err) => {
            reversing.value = false;
            settingStore.toggleSnackbar({ status: true, msg: err?.response?.data?.responseMsg || 'Rikthimi deshtoi.' });
        });
}

// ─── Export ───
function exportPdf() {
    const entries = activeTab.value === 'Income' ? incomeEntries.value : expenseEntries.value;
    const doc = new jsPDF();
    const title = `Raporti Ditor - ${activeTab.value === 'Income' ? 'Hyrjet' : 'Daljet'} - ${selectedDateDisplay.value || 'Të gjitha datat'}`;
    doc.setFontSize(14);
    doc.text(title, 14, 18);

    autoTable(doc, {
        startY: 26,
        head: [['#', 'Data', 'Emri i plotë', 'Shuma', 'Përshkrimi', 'Burimi']],
        body: entries.map(e => [
            e.serialNumber,
            e.entryDate,
            e.fullName,
            formatCurrency(e.amount),
            e.description,
            sourceLabel(e.sourceType),
        ]),
        styles: { fontSize: 9 },
        headStyles: { fillColor: [25, 118, 210] },
    });

    const totalAmt = entries.reduce((s, e) => s + (e.amount || 0), 0);
    doc.setFontSize(11);
    doc.text(`Totali: ${formatCurrency(totalAmt)}`, 14, doc.lastAutoTable.finalY + 10);

    doc.save(`raporti-ditor-${activeTab.value === 'Income' ? 'hyrjet' : 'daljet'}-${selectedDateStr.value || 'te-gjitha'}.pdf`);
}

function exportExcel() {
    const entries = activeTab.value === 'Income' ? incomeEntries.value : expenseEntries.value;
    // Build CSV manually
    const headers = ['#', 'Data', 'Emri i plotë', 'Shuma', 'Përshkrimi', 'Burimi'];
    const rows = entries.map(e => [
        e.serialNumber,
        e.entryDate,
        e.fullName,
        e.amount,
        e.description,
        sourceLabel(e.sourceType),
    ]);

    let csv = headers.join(',') + '\n';
    rows.forEach(r => {
        csv += r.map(v => `"${String(v ?? '').replace(/"/g, '""')}"`).join(',') + '\n';
    });

    const blob = new Blob(['\uFEFF' + csv], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = `raporti-ditor-${activeTab.value === 'Income' ? 'hyrjet' : 'daljet'}-${selectedDateStr.value || 'te-gjitha'}.csv`;
    link.click();
    URL.revokeObjectURL(url);
}

// ─── Init ───
onMounted(() => {
    loadEntries();
    loadDayStatus();
});
</script>

<style scoped>
/* ─── Stats horizontal scroll ─── */
.stats-scroll-wrap {
    width: 100%;
}

.stats-scroll {
    display: flex;
    gap: 16px;
}

.stat-card {
    border-radius: 12px;
    transition: transform 0.15s ease;
    flex: 1 1 0;
    min-width: 0;
}

.stat-card:hover {
    transform: translateY(-2px);
}

.ledger-table :deep(th) {
    font-weight: 700 !important;
    text-transform: uppercase;
    font-size: 0.75rem !important;
    letter-spacing: 0.05em;
}

.ledger-table :deep(td) {
    font-size: 0.875rem;
}

@media (max-width: 600px) {
    .stats-scroll-wrap {
        overflow-x: auto;
        -webkit-overflow-scrolling: touch;
        margin-left: -12px;
        margin-right: -12px;
        padding: 0 12px;
    }

    .stats-scroll {
        min-width: max-content;
        gap: 10px;
        padding-bottom: 4px;
    }

    .stat-card {
        flex: 0 0 auto;
        min-width: 160px;
    }

    .stat-card :deep(.v-card-text) {
        padding: 10px 12px !important;
    }

    .stat-card :deep(.text-h6) {
        font-size: 0.95rem !important;
    }

    .stat-card :deep(.v-avatar) {
        width: 36px !important;
        height: 36px !important;
    }

    .stat-card :deep(.v-avatar .v-icon) {
        font-size: 18px !important;
    }

    .ledger-table :deep(thead th),
    .ledger-table :deep(td) {
        padding: 6px 8px !important;
        font-size: 0.75rem !important;
    }
}
</style>
