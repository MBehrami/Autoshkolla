<template>
    <v-menu v-model="open" location="bottom end" :close-on-content-click="false" @update:model-value="(v) => v && store.loadInbox()">
        <template #activator="{ props: menuProps }">
            <v-btn icon variant="text" size="small" class="topbar-action-btn" v-bind="menuProps">
                <v-badge :model-value="store.unreadCount > 0" :content="store.unreadCount" color="error" max="99">
                    <v-icon size="20">mdi-bell-outline</v-icon>
                </v-badge>
                <v-tooltip activator="parent" location="bottom">Njoftimet</v-tooltip>
            </v-btn>
        </template>
        <v-card width="360" max-height="480" class="d-flex flex-column">
            <v-card-title class="d-flex align-center text-subtitle-1">
                Njoftimet
                <v-spacer></v-spacer>
                <v-btn v-if="store.unreadCount > 0" size="small" variant="text" icon="mdi-check-all" @click="store.markAllRead()">
                    <v-icon>mdi-check-all</v-icon>
                    <v-tooltip activator="parent" location="bottom">Shëno të gjitha si të lexuara</v-tooltip>
                </v-btn>
            </v-card-title>
            <v-divider></v-divider>
            <v-list class="overflow-y-auto" lines="three" density="compact">
                <v-list-item v-for="n in store.inbox" :key="n.notificationId" :class="{ unread: !n.readAt }" @click="store.markRead(n)">
                    <v-list-item-title class="font-weight-medium">{{ n.subject }}</v-list-item-title>
                    <v-list-item-subtitle>{{ n.body }}</v-list-item-subtitle>
                    <template #append>
                        <span class="text-caption text-medium-emphasis">{{ formatDateForDisplay(fromUtc(n.createdAt)) }}</span>
                    </template>
                </v-list-item>
                <v-list-item v-if="!store.inbox.length" subtitle="Nuk ka njoftime."></v-list-item>
            </v-list>
        </v-card>
    </v-menu>
</template>

<script setup>
import { onBeforeUnmount, onMounted, ref } from 'vue'
import { fromUtc, useNotificationStore } from '@/store/NotificationStore'
import { formatDateForDisplay } from '@/utils/date'

const store = useNotificationStore()
const open = ref(false)

// Badge refresh: once a minute, and only while the tab is visible.
const refresh = () => document.visibilityState === 'visible' && store.refreshUnread().catch(() => {})
let timer
onMounted(() => {
    refresh()
    timer = setInterval(refresh, 60_000)
    document.addEventListener('visibilitychange', refresh)
})
onBeforeUnmount(() => {
    clearInterval(timer)
    document.removeEventListener('visibilitychange', refresh)
})
</script>

<style scoped>
.unread {
    background: rgba(var(--v-theme-primary), 0.06);
}
</style>
