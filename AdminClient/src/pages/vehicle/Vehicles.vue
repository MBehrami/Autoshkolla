<template>
    <div class="page-container">
        <div class="page-header d-flex flex-wrap align-center justify-space-between ga-3">
            <div>
                <div class="page-title">Automjetet</div>
                <div class="page-subtitle">Menaxhoni listën e automjeteve</div>
            </div>
            <v-dialog v-model="dialog" max-width="900" scrollable>
                <template v-slot:activator="{ props: activatorProps }">
                    <v-btn v-bind="activatorProps" color="primary" variant="elevated"
                        class="text-none" prepend-icon="mdi-plus" size="default">
                        Regjistro Automjet
                    </v-btn>
                </template>
                <VehicleForm
                    v-model="dialog"
                    :vehicle="editedVehicle"
                    :vehicle-id="editedVehicleId"
                    :is-edit="editedIndex > -1"
                    @saved="handleSaved"
                />
            </v-dialog>
        </div>

        <v-card class="table-card">
            <div class="filter-bar">
                <div class="export-group">
                    <v-btn variant="outlined" color="success" class="text-none" prepend-icon="mdi-file-excel">
                        <download-excel :data="items" :fields="headersExcel" type="xlsx" worksheet="Të dhënat"
                            name="automjetet.xlsx">Excel</download-excel>
                    </v-btn>
                    <v-btn variant="outlined" color="error" class="text-none" prepend-icon="mdi-file-pdf-box"
                        @click.stop="exportPdf">PDF</v-btn>
                </div>
                <v-spacer></v-spacer>
                <div class="filter-inputs">
                    <v-text-field
                        v-model="searchText"
                        label="Kërko (Tabelat ose Modelin)"
                        prepend-inner-icon="mdi-magnify"
                        clearable
                        class="filter-field filter-field--search"
                        @update:model-value="handleSearch"
                    ></v-text-field>
                    <v-select
                        v-model="statusFilter"
                        :items="statusOptions"
                        item-title="label"
                        item-value="value"
                        label="Statusi"
                        clearable
                        class="filter-field filter-field--status"
                        @update:model-value="loadVehicles"
                    ></v-select>
                </div>
            </div>

            <v-data-table
                :headers="headers"
                :items="items"
                :loading="loading"
            >
                <template v-slot:item.statusDisplay="{ item }">
                    <v-chip
                        :color="item.isActive ? 'success' : 'grey'"
                        size="small"
                        variant="elevated"
                    >
                        {{ item.isActive ? 'Aktiv' : 'Joaktiv' }}
                    </v-chip>
                </template>
                <template v-slot:item.actions="{ item }">
                    <div class="d-flex align-center ga-1">
                        <v-btn rounded="lg" size="36" icon variant="tonal" color="info" @click.stop="viewItem(item)">
                            <v-icon size="20">mdi-eye-outline</v-icon>
                            <v-tooltip activator="parent" location="top">Shiko detajet</v-tooltip>
                        </v-btn>
                        <v-btn rounded="lg" size="36" icon variant="tonal" color="secondary" @click.stop="editItem(item)">
                            <v-icon size="20">mdi-pencil-outline</v-icon>
                            <v-tooltip activator="parent" location="top">Ndrysho</v-tooltip>
                        </v-btn>
                        <v-btn rounded="lg" size="36" icon variant="tonal" :color="item.isActive ? 'warning' : 'success'"
                            :loading="togglingId === item.vehicleId" @click.stop="toggleStatus(item)">
                            <v-icon size="20">{{ item.isActive ? 'mdi-close-circle-outline' : 'mdi-check-circle-outline' }}</v-icon>
                            <v-tooltip activator="parent" location="top">{{ item.isActive ? 'Çaktivizo' : 'Aktivizo' }}</v-tooltip>
                        </v-btn>
                    </div>
                </template>
            </v-data-table>
        </v-card>

        <!-- Vehicle Details Dialog -->
        <v-dialog v-model="viewDialog" max-width="950" scrollable>
            <VehicleDetails
                v-if="viewDialog"
                :vehicle-id="viewingVehicleId"
                @close="viewDialog = false"
            />
        </v-dialog>
    </div>
</template>

<script setup>
import { useVehicleStore } from '@/store/VehicleStore';
import { useSettingStore } from '@/store/SettingStore';
import { storeToRefs } from 'pinia';
import { ref, onMounted, watch } from 'vue';
import jsPDF from 'jspdf';
import autoTable from 'jspdf-autotable';
import DownloadExcel from 'vue-json-excel3';
import VehicleForm from '@/components/vehicle/VehicleForm.vue';
import VehicleDetails from '@/components/vehicle/VehicleDetails.vue';
import { formatDateForDisplay } from '@/utils/date';

const vehicleStore = useVehicleStore();
const settingStore = useSettingStore();
const { loading } = storeToRefs(vehicleStore);

const headers = [
    { title: 'Tabela', key: 'plateNumber' },
    { title: 'Modeli', key: 'type' },
    { title: 'Marka', key: 'brand' },
    { title: 'Transmisioni', key: 'transmissionDisplay' },
    { title: 'Data e Regjistrimit', key: 'registrationDateDisplay' },
    { title: 'Koha e 6 mujorit', key: 'sixMonthDateDisplay' },
    { title: 'Data e Skadimit', key: 'expiryDateDisplay' },
    { title: 'Ngjyra', key: 'color' },
    { title: 'Atesti Nr.', key: 'certificateNumber' },
    { title: 'Statusi', key: 'statusDisplay', sortable: false },
    { title: 'Veprimet', key: 'actions', sortable: false }
];

const headersExcel = {
    'Tabela': 'plateNumber',
    'Numri i shasis': 'chassisNumber',
    'Ngjyra': 'color',
    'Modeli': 'type',
    'Marka': 'brand',
    'Transmisioni': 'transmissionDisplay',
    'Data e Regjistrimit': 'registrationDateDisplay',
    'Koha e 6 mujorit': 'sixMonthDateDisplay',
    'Data e Skadimit': 'expiryDateDisplay',
    'Atesti Nr.': 'certificateNumber',
    'Statusi': 'statusLabel',
};

const headersPdf = ['Tabela', 'Nr. i shasis', 'Ngjyra', 'Modeli', 'Marka', 'Transmisioni', 'Data e Regj.', 'Koha e 6 mujorit', 'Data e Skadimit', 'Atesti Nr.', 'Statusi'];

const statusOptions = [
    { label: 'Aktiv', value: 'active' },
    { label: 'Joaktiv', value: 'inactive' },
    { label: 'Te Gjitha', value: 'all' },
];

const items = ref([]);
const searchText = ref('');
const statusFilter = ref('active');
const dialog = ref(false);
const editedIndex = ref(-1);
const editedVehicle = ref(null);
const editedVehicleId = ref(null);
const togglingId = ref(null);

const viewDialog = ref(false);
const viewingVehicleId = ref(null);

const transmissionLabel = (value) => (value === 'Automatic' ? 'Automatik' : value || '');

let searchTimeout = null;
const handleSearch = () => {
    if (searchTimeout) clearTimeout(searchTimeout);
    searchTimeout = setTimeout(() => { loadVehicles(); }, 500);
};

function normalizeVehicle(row) {
    if (!row || typeof row !== 'object') return null;
    const active = row.isActive ?? row.IsActive ?? true;
    return {
        id: row.vehicleId ?? row.VehicleId,
        vehicleId: row.vehicleId ?? row.VehicleId,
        plateNumber: row.plateNumber ?? row.PlateNumber ?? '',
        chassisNumber: row.chassisNumber ?? row.ChassisNumber ?? '',
        color: row.color ?? row.Color ?? '',
        type: row.type ?? row.Type ?? '',
        brand: row.brand ?? row.Brand ?? '',
        transmission: row.transmission ?? row.Transmission ?? '',
        transmissionDisplay: transmissionLabel(row.transmission ?? row.Transmission ?? ''),
        registrationDate: row.registrationDate ?? row.RegistrationDate ?? '',
        sixMonthDate: row.sixMonthDate ?? row.SixMonthDate ?? '',
        expiryDate: row.expiryDate ?? row.ExpiryDate ?? '',
        registrationDateDisplay: formatDateForDisplay(row.registrationDate ?? row.RegistrationDate ?? ''),
        sixMonthDateDisplay: formatDateForDisplay(row.sixMonthDate ?? row.SixMonthDate ?? ''),
        expiryDateDisplay: formatDateForDisplay(row.expiryDate ?? row.ExpiryDate ?? ''),
        certificateNumber: row.certificateNumber ?? row.CertificateNumber ?? '',
        isActive: active,
        statusLabel: active ? 'Aktiv' : 'Joaktiv',
    };
}

const loadVehicles = () => {
    vehicleStore.getVehiclesList(searchText.value || null, statusFilter.value || 'active')
        .then((response) => {
            const body = response?.data;
            const rawData = body?.data ?? body?.Data ?? [];
            items.value = rawData.map(normalizeVehicle).filter(Boolean);
        })
        .catch(() => {
            items.value = [];
            settingStore.toggleSnackbar({ status: true, msg: 'Gabim gjate ngarkimit te automjeteve' });
        });
};

const viewItem = (item) => {
    viewingVehicleId.value = item.vehicleId;
    viewDialog.value = true;
};

const editItem = (item) => {
    editedIndex.value = items.value.indexOf(item);
    editedVehicle.value = { ...item };
    editedVehicleId.value = item.vehicleId;
    dialog.value = true;
};

const handleSaved = () => {
    dialog.value = false;
    editedIndex.value = -1;
    editedVehicle.value = null;
    editedVehicleId.value = null;
    loadVehicles();
};

const toggleStatus = async (item) => {
    togglingId.value = item.vehicleId;
    try {
        const response = await vehicleStore.toggleVehicleStatus(item.vehicleId);
        const body = response?.data;
        settingStore.toggleSnackbar({ status: true, msg: body?.responseMsg || body?.ResponseMsg || 'Statusi u ndryshua' });
        loadVehicles();
    } catch (err) {
        settingStore.toggleSnackbar({ status: true, msg: err?.response?.data?.responseMsg || 'Gabim gjate ndryshimit te statusit' });
    } finally {
        togglingId.value = null;
    }
};

const exportPdf = () => {
    const doc = new jsPDF({ orientation: 'landscape' });
    doc.text('Automjetet', 14, 10);
    const bodyRows = items.value.map((r) => [
        r.plateNumber, r.chassisNumber, r.color, r.type, r.brand, r.transmissionDisplay, r.registrationDateDisplay, r.sixMonthDateDisplay, r.expiryDateDisplay, r.certificateNumber, r.statusLabel
    ]);
    autoTable(doc, { head: [headersPdf], body: bodyRows });
    doc.save('automjetet.pdf');
};

onMounted(() => { loadVehicles(); });

watch(dialog, (val) => {
    if (!val) {
        editedIndex.value = -1;
        editedVehicle.value = null;
        editedVehicleId.value = null;
    }
});
</script>

<style scoped>
.filter-inputs {
    display: flex;
    align-items: center;
    gap: 10px;
    flex-wrap: wrap;
}

.filter-field--search {
    min-width: 240px;
}

.filter-field--status {
    min-width: 140px;
}

@media (max-width: 960px) {
    .filter-bar {
        flex-direction: column !important;
        align-items: stretch !important;
    }

    .filter-inputs {
        width: 100%;
    }

    .filter-field--search,
    .filter-field--status {
        min-width: 0;
        flex: 1;
    }
}

@media (max-width: 600px) {
    .filter-inputs {
        flex-direction: column;
    }

    .filter-field--search,
    .filter-field--status {
        width: 100%;
    }

    .export-group {
        width: 100%;
    }

    .export-group .v-btn {
        flex: 1;
    }
}
</style>
