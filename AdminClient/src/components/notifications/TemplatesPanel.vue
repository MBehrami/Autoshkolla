<template>
    <div>
        <v-table density="comfortable">
            <thead>
                <tr><th>Emri</th><th>Kodi</th><th>Kanali</th><th>Aktiv</th><th></th></tr>
            </thead>
            <tbody>
                <tr v-for="t in templates" :key="t.notificationTemplateId">
                    <td>{{ t.name }}</td>
                    <td><code>{{ t.code }}</code></td>
                    <td>{{ channelLabels[t.channel] }}</td>
                    <td><v-icon :color="t.isActive ? 'success' : 'grey'">{{ t.isActive ? 'mdi-check-circle' : 'mdi-minus-circle' }}</v-icon></td>
                    <td class="text-right"><v-btn color="secondary" rounded="lg" size="36" variant="tonal" icon @click="edit(t)"><v-icon size="20">mdi-pencil</v-icon></v-btn></td>
                </tr>
            </tbody>
        </v-table>

        <v-dialog v-model="dialog" max-width="1100">
            <v-card v-if="current" :title="current.name" :subtitle="`${current.code} · ${channelLabels[current.channel]}`">
                <v-card-text>
                    <div class="mb-3 text-body-2">
                        Fushat e disponueshme:
                        <v-chip v-for="p in placeholders" :key="p" size="small" class="ma-1" @click="insert(p)">{{ tag(p) }}</v-chip>
                    </div>
                    <v-row>
                        <v-col cols="12" md="6">
                            <v-text-field v-if="current.code !== 'EmailLayout'" v-model="current.subject" label="Subjekti" variant="outlined" class="mb-4"></v-text-field>
                            <v-textarea ref="bodyField" v-model="current.body" label="Trupi" variant="outlined" rows="16"
                                class="font-monospace" :hint="current.channel === 'Email' ? 'HTML' : 'Tekst i thjeshtë'" persistent-hint></v-textarea>
                            <v-switch v-model="current.isActive" label="Aktiv" hide-details inset></v-switch>
                        </v-col>
                        <v-col cols="12" md="6">
                            <div class="text-subtitle-2 mb-1">Parapamja <span v-if="preview.subject">— {{ preview.subject }}</span></div>
                            <!-- sandbox: admin-edited HTML is shown without scripts or same-origin access -->
                            <iframe sandbox="" :srcdoc="preview.body" class="preview"></iframe>
                        </v-col>
                    </v-row>
                </v-card-text>
                <v-card-actions>
                    <v-spacer></v-spacer>
                    <v-btn variant="outlined" text="Mbyll" @click="dialog = false"></v-btn>
                    <v-btn :loading="saving" text="Ruaj" color="primary" variant="elevated" @click="save"></v-btn>
                </v-card-actions>
            </v-card>
        </v-dialog>
    </div>
</template>

<script setup>
import { computed, nextTick, ref, watch } from 'vue'
import { useNotificationStore } from '@/store/NotificationStore'
import { useSettingStore } from '@/store/SettingStore'

const store = useNotificationStore()
const settingStore = useSettingStore()
const templates = ref([])
const dialog = ref(false)
const current = ref(null)
const saving = ref(false)
const preview = ref({ subject: '', body: '' })
const bodyField = ref(null)

const tag = (p) => `{{${p}}}`
const placeholders = computed(() => (current.value?.placeholders ?? '').split(',').map((p) => p.trim()).filter(Boolean))

const load = async () => (templates.value = (await store.getTemplates()).data)

const edit = (t) => {
    current.value = { ...t }
    preview.value = { subject: "", body: "" }
    dialog.value = true
}

// Debounced server-side preview, so it matches exactly what will be sent (layout and HTML encoding included).
let timer
watch(() => current.value && [current.value.subject, current.value.body], () => {
    clearTimeout(timer)
    timer = setTimeout(async () => {
        if (!current.value) return
        const { notificationTemplateId: id, subject, body } = current.value
        preview.value = (await store.previewTemplate(id, { subject, body })).data
    }, 400)
}, { immediate: true })

const insert = async (p) => {
    const el = bodyField.value?.$el.querySelector('textarea')
    const pos = el?.selectionStart ?? current.value.body.length
    current.value.body = current.value.body.slice(0, pos) + tag(p) + current.value.body.slice(pos)
    await nextTick()
    el?.focus()
}

const save = async () => {
    saving.value = true
    try {
        const { notificationTemplateId: id, subject, body, isActive } = current.value
        settingStore.toggleSnackbar({ status: true, msg: (await store.updateTemplate(id, { subject, body, isActive })).data.responseMsg })
        dialog.value = false
        await load()
    } catch (e) {
        settingStore.toggleSnackbar({ status: true, msg: e.response?.data?.responseMsg ?? 'Ruajtja dështoi' })
    } finally {
        saving.value = false
    }
}

load()
</script>

<style scoped>
.preview {
    width: 100%;
    height: 460px;
    border: 1px solid rgba(0, 0, 0, 0.12);
    border-radius: 4px;
    background: #fff;
}
</style>
