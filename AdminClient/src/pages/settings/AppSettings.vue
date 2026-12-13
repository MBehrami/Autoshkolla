<template>
    <v-container>
        <v-expansion-panels>
            <v-expansion-panel title="Konfigurimet e Përgjithshme" class="font-weight-bold">
                <v-expansion-panel-text>
                    <div class="d-flex flex-column align-center text-center py-8">
                        <v-icon icon="mdi-hammer-wrench" size="48" color="grey"></v-icon>
                        <div class="text-h6 mt-3">Së shpejti</div>
                        <div class="text-body-2 text-grey-darken-1 font-weight-regular">Kjo pjesë është në ndërtim.</div>
                    </div>
                </v-expansion-panel-text>
            </v-expansion-panel>
            <v-expansion-panel title="Email (SMTP)" class="font-weight-bold">
                <v-expansion-panel-text>
                    <EmailSettingsPanel />
                </v-expansion-panel-text>
            </v-expansion-panel>
            <v-expansion-panel title="Shabllonet e njoftimeve" class="font-weight-bold">
                <v-expansion-panel-text>
                    <TemplatesPanel />
                </v-expansion-panel-text>
            </v-expansion-panel>
            <v-expansion-panel title="Regjistri i njoftimeve" class="font-weight-bold">
                <v-expansion-panel-text>
                    <NotificationLogPanel />
                </v-expansion-panel-text>
            </v-expansion-panel>
        </v-expansion-panels>
    </v-container>

</template>

<script setup>
import EmailSettingsPanel from '@/components/notifications/EmailSettingsPanel.vue';
import TemplatesPanel from '@/components/notifications/TemplatesPanel.vue';
import NotificationLogPanel from '@/components/notifications/NotificationLogPanel.vue';
</script>
