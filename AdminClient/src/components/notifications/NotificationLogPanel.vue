<template>
    <div>
        <v-row density="compact">
            <v-col cols="12" md="3" sm="6">
                <v-select v-model="filters.status" :items="statusItems" label="Statusi" variant="outlined" clearable></v-select>
            </v-col>
            <v-col cols="12" md="3" sm="6">
                <v-select v-model="filters.channel" :items="channelItems" label="Kanali" variant="outlined" clearable></v-select>
            </v-col>
            <v-col cols="12" md="4" sm="6">
                <v-text-field v-model="filters.search" label="Kërko (email / subjekt)" variant="outlined" clearable
                    prepend-inner-icon="mdi-magnify"></v-text-field>
            </v-col>
            <v-col cols="12" md="2" sm="6" class="d-flex align-center">
                <v-btn color="secondary" rounded="lg" size="36" variant="tonal" icon @click="load"><v-icon size="20">mdi-refresh</v-icon></v-btn>
            </v-col>
        </v-row>

        <v-data-table-server :headers="headers" :items="items" :items-length="total" :loading="loading"
            v-model:page="page" v-model:items-per-page="pageSize" density="compact" @update:options="load">
            <template #item.status="{ item }">
                <v-chip size="small" :color="statusColors[item.status]">{{ statusLabels[item.status] }}</v-chip>
            </template>
            <template #item.channel="{ item }">{{ channelLabels[item.channel] }}</template>
            <template #item.createdAt="{ item }">{{ format(item.createdAt) }}</template>
            <template #item.sentAt="{ item }">{{ format(item.sentAt) }}</template>
            <template #item.lastError="{ item }">
                <div class="error-cell text-error text-caption" :title="item.lastError">{{ item.lastError }}</div>
                <div v-if="item.status === 0 && item.attemptCount > 0" class="text-caption">Provë tjetër: {{ format(item.nextAttemptAt) }}</div>
            </template>
            <template #item.actions="{ item }">
                <v-btn color="secondary" rounded="lg" size="36" variant="tonal" icon @click="show(item)"><v-icon size="20">mdi-eye</v-icon></v-btn>
                <v-btn color="secondary" rounded="lg" v-if="item.status === 3" size="36" variant="tonal" icon title="Provo përsëri" @click="act(store.retry, item)"><v-icon size="20">mdi-restart</v-icon></v-btn>
                <v-btn color="secondary" rounded="lg" v-if="item.status === 0" size="36" variant="tonal" icon title="Anulo" @click="act(store.cancel, item)"><v-icon size="20">mdi-cancel</v-icon></v-btn>
            </template>
        </v-data-table-server>

        <v-dialog v-model="dialog" max-width="800">
            <v-card :title="body.subject || '(pa subjekt)'">
                <v-card-text>
                    <iframe sandbox="" :srcdoc="body.body" class="preview"></iframe>
                </v-card-text>
                <v-card-actions><v-spacer></v-spacer><v-btn variant="outlined" text="Mbyll" @click="dialog = false"></v-btn></v-card-actions>
            </v-card>
        </v-dialog>
    </div>
</template>

<script setup>
import { ref, watch } from 'vue'
import { channelLabels, fromUtc, statusColors, statusLabels, useNotificationStore } from '@/store/NotificationStore'
import { useSettingStore } from '@/store/SettingStore'
import { formatDateTimeForDisplay } from '@/utils/date'

const store = useNotificationStore()
const settingStore = useSettingStore()
const headers = [
    { title: 'Krijuar', key: 'createdAt', sortable: false },
    { title: 'Kanali', key: 'channel', sortable: false },
    { title: 'Shablloni', key: 'templateCode', sortable: false },
    { title: 'Marrësi', key: 'toAddress', sortable: false },
    { title: 'Subjekti', key: 'subject', sortable: false },
    { title: 'Statusi', key: 'status', sortable: false },
    { title: 'Prova', key: 'attemptCount', sortable: false },
    { title: 'Dërguar', key: 'sentAt', sortable: false },
    { title: 'Gabimi', key: 'lastError', sortable: false },
    { title: '', key: 'actions', sortable: false, align: 'end' },
]
const channelItems = Object.entries(channelLabels).map(([value, title]) => ({ title, value }))
const statusItems = statusLabels.map((title, value) => ({ title, value }))
const filters = ref({ status: null, channel: null, search: '' })
const items = ref([])
const total = ref(0)
const page = ref(1)
const pageSize = ref(25)
const loading = ref(false)
const dialog = ref(false)
const body = ref({ subject: '', body: '' })

const format = (v) => formatDateTimeForDisplay(fromUtc(v))

const load = async () => {
    loading.value = true
    try {
        const { data } = await store.getLog({ page: page.value, pageSize: pageSize.value, ...filters.value })
        items.value = data.items
        total.value = data.total
    } finally {
        loading.value = false
    }
}

let timer
watch(filters, () => {
    clearTimeout(timer)
    timer = setTimeout(() => (page.value === 1 ? load() : (page.value = 1)), 300)
}, { deep: true })

const show = async (item) => {
    body.value = (await store.getLogBody(item.notificationId)).data
    dialog.value = true
}

const act = async (action, item) => {
    try {
        settingStore.toggleSnackbar({ status: true, msg: (await action(item.notificationId)).data.responseMsg })
    } catch (e) {
        settingStore.toggleSnackbar({ status: true, msg: e.response?.data?.responseMsg ?? 'Veprimi dështoi' })
    }
    await load()
}
</script>

<style scoped>
.preview {
    width: 100%;
    height: 420px;
    border: 1px solid rgba(0, 0, 0, 0.12);
    border-radius: 4px;
    background: #fff;
}
.error-cell {
    max-width: 220px;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}
</style>
