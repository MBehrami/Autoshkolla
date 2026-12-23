import { defineStore } from "pinia";
import API from "./API";

const settings = "/api/NotificationSettings";
const inbox = "/api/Notifications";

// API dates are UTC without a "Z" suffix; parse them as UTC so they display in local time.
export const fromUtc = (value) => (value ? new Date(value.endsWith("Z") ? value : value + "Z") : null);

export const channelLabels = { Email: "Email", InApp: "Në aplikacion" };
export const statusLabels = ["Në pritje", "Në proces", "Dërguar", "Dështuar", "Anuluar"];
export const statusColors = ["warning", "info", "success", "error", "grey"];

export const useNotificationStore = defineStore("notificationStore", {
  state: () => ({ unreadCount: 0, inbox: [] }),
  actions: {
    // ── Settings (Admin / SuperAdmin) ──
    getEmailSettings: () => API.get(`${settings}/GetEmailSettings`),
    updateEmailSettings: (model) => API.put(`${settings}/UpdateEmailSettings`, model),
    sendTestEmail: (to) => API.post(`${settings}/SendTestEmail`, { to }),
    getTemplates: () => API.get(`${settings}/GetTemplates`),
    updateTemplate: (id, model) => API.put(`${settings}/UpdateTemplate/${id}`, model),
    previewTemplate: (id, model) => API.post(`${settings}/PreviewTemplate/${id}`, model),
    getLog: (params) => API.get(`${settings}/GetLog`, { params }),
    getLogBody: (id) => API.get(`${settings}/GetLogBody/${id}`),
    retry: (id) => API.post(`${settings}/Retry/${id}`),
    cancel: (id) => API.post(`${settings}/Cancel/${id}`),

    // ── Inbox of the signed-in user ──
    async refreshUnread() {
      this.unreadCount = (await API.get(`${inbox}/UnreadCount`)).data;
    },
    async loadInbox() {
      this.inbox = (await API.get(`${inbox}/Mine`)).data;
    },
    async markRead(item) {
      if (item.readAt) return;
      await API.post(`${inbox}/MarkRead/${item.notificationId}`);
      item.readAt = new Date().toISOString();
      this.unreadCount = Math.max(0, this.unreadCount - 1);
    },
    async markAllRead() {
      await API.post(`${inbox}/MarkAllRead`);
      this.inbox.forEach((n) => (n.readAt ??= new Date().toISOString()));
      this.unreadCount = 0;
    },
  },
});
