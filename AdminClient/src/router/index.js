import { createRouter, createWebHistory } from "vue-router";
import SignIn from "@/pages/signIn/SignIn.vue";
import PasswordChange from "@/pages/user/PasswordChange.vue";
import Profile from "@/pages/user/Profile.vue";
import Dashboard from "@/pages/dashboard/Dashboard.vue";
import AppSettings from "@/pages/settings/AppSettings.vue";
import NotFound from "@/pages/error/NotFound.vue";
import OtherError from "@/pages/error/OtherError.vue";
import AccessDenied from "@/pages/error/AccessDenied.vue";
import ErrorLog from "@/pages/logs/ErrorLog.vue";
import BrowseLog from "@/pages/logs/BrowseLog.vue";
import Users from "@/pages/user/Users.vue";
import UserRole from "@/pages/user/UserRole.vue";
import Menus from "@/pages/menu/Menus.vue";
import MenuGroup from "@/pages/menu/MenuGroup.vue";
import ResetPassword from "@/pages/user/ResetPassword.vue";
import Candidates from "@/pages/candidate/Candidates.vue";
import Instructors from "@/pages/instructor/Instructors.vue";
import Vehicles from "@/pages/vehicle/Vehicles.vue";
import VehicleFuel from "@/pages/vehicle/VehicleFuel.vue";
import VehicleServices from "@/pages/vehicle/VehicleServices.vue";
import DrivingSessions from "@/pages/candidate/DrivingSessions.vue";
import Schedules from "@/pages/schedule/Schedules.vue";
import DailyReport from "@/pages/report/DailyReport.vue";
import CandidateView from "@/pages/candidate/CandidateView.vue";
import CandidateEdit from "@/pages/candidate/CandidateEdit.vue";
import CandidateAccounts from "@/pages/etestimi/CandidateAccounts.vue";
import ExamManagement from "@/pages/etestimi/ExamManagement.vue";
import AdditionalLessons from "@/pages/additional-lessons/AdditionalLessons.vue";

// Helper: get current user's role name from stored profile
function getRoleName() {
  try {
    const profile = JSON.parse(localStorage.getItem("profile") || "{}");
    return profile?.obj?.roleName || profile?.obj?.RoleName || "";
  } catch {
    return "";
  }
}

// Helper: check if a valid and non-expired session token exists
function isAuthenticated() {
  try {
    const profile = JSON.parse(localStorage.getItem("profile") || "{}");
    if (!profile?.token) return false;
    const parts = profile.token.split(".");
    if (parts.length !== 3) return false;
    const payload = JSON.parse(atob(parts[1]));
    if (payload.exp && payload.exp * 1000 < Date.now()) {
      localStorage.removeItem("profile");
      return false;
    }
    return true;
  } catch {
    return false;
  }
}

const routes = [
  { path: "/", redirect: () => (getRoleName() ? "/dashboard" : "/signIn") },
  {
    path: "/signIn",
    name: "SignIn",
    component: SignIn,
    meta: { title: "Kyçja", public: true },
  },
  { path: "/dashboard", name: "Dashboard", component: Dashboard, meta: { title: "Paneli" } },
  {
    path: "/password-change",
    name: "PasswordChange",
    component: PasswordChange,
    meta: { title: "Fjalëkalimi" },
  },
  { path: "/profile", name: "Profile", component: Profile, meta: { title: "Profili" } },

  // ─── System pages (SuperAdmin only) ───
  { path: "/settings", name: "AppSettings", component: AppSettings, meta: { title: "Cilësimet", superAdminOnly: true } },
  { path: "/error-log", name: "ErrorLog", component: ErrorLog, meta: { title: "Regjistri i Gabimeve", superAdminOnly: true } },
  { path: "/browse-log", name: "BrowseLog", component: BrowseLog, meta: { title: "Regjistri i Shfletimit", superAdminOnly: true } },
  { path: "/menu", name: "Menus", component: Menus, meta: { title: "Menytë", superAdminOnly: true } },
  { path: "/menu-group", name: "MenuGroup", component: MenuGroup, meta: { title: "Grupet e Menyve", superAdminOnly: true } },
  { path: "/users", name: "Users", component: Users, meta: { title: "Përdoruesit", superAdminOnly: true } },
  { path: "/user-role", name: "UserRole", component: UserRole, meta: { title: "Rolet e Përdoruesit", superAdminOnly: true } },

  // ─── Admin + SuperAdmin pages ───
  {
    path: "/driving-sessions",
    name: "DrivingSessions",
    component: DrivingSessions,
    meta: { title: "Vozitjet", adminOnly: true },
  },
  {
    path: "/daily-report",
    name: "DailyReport",
    component: DailyReport,
    meta: { title: "Raporti Ditor", adminOnly: true },
  },

  // ─── E-Testimi Management (Admin + SuperAdmin) ───
  {
    path: "/etestimi/candidate-accounts",
    name: "CandidateAccounts",
    component: CandidateAccounts,
    meta: { title: "Llogaritë e Kandidatëve", adminOnly: true },
  },
  {
    path: "/etestimi/exams",
    name: "ExamManagement",
    component: ExamManagement,
    meta: { title: "Menaxhimi i Testimeve", adminOnly: true },
  },

  // ─── Additional Lessons (Admin + SuperAdmin) ───
  {
    path: "/additional-lessons",
    name: "AdditionalLessons",
    component: AdditionalLessons,
    meta: { title: "Orë Shtesë", adminOnly: true },
  },

  // ─── General pages ───
  { path: "/errors", name: "OtherError", component: OtherError, meta: { title: "Gabim", public: true } },
  { path: "/access-denied", name: "AccessDenied", component: AccessDenied, meta: { title: "Qasja u refuzua" } },
  { path: "/candidates", name: "Candidates", component: Candidates, meta: { title: "Kandidatët" } },
  { path: "/candidates/:id", name: "CandidateView", component: CandidateView, props: true, meta: { title: "Detajet e kandidatit" } },
  { path: "/candidates/:id/edit", name: "CandidateEdit", component: CandidateEdit, props: true, meta: { title: "Ndrysho kandidatin" } },
  { path: "/instructors", name: "Instructors", component: Instructors, meta: { title: "Instruktorët", adminOnly: true } },
  { path: "/vehicles", name: "Vehicles", component: Vehicles, meta: { title: "Automjetet", adminOnly: true } },
  { path: "/vehicle-fuel", name: "VehicleFuel", component: VehicleFuel, meta: { title: "Derivatet e Automjeteve" } },
  { path: "/vehicle-services", name: "VehicleServices", component: VehicleServices, meta: { title: "Serviset e Automjeteve", adminOnly: true } },
  { path: "/schedules", name: "Schedules", component: Schedules, meta: { title: "Oraret" } },
  {
    path: "/password-reset/:token",
    name: "ResetPassword",
    component: ResetPassword,
    meta: { title: "Rivendos fjalëkalimin", public: true },
  },
  { path: "/:pathMatch(.*)*", name: "NotFound", component: NotFound, meta: { title: "Faqja nuk u gjet" } },
];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

const appInitialData = JSON.parse(localStorage.getItem("allSettings")) || {};

router.beforeEach((to, from, next) => {
  const role = getRoleName();
  const isSuperAdmin = role === "SuperAdmin";
  const isAdmin = role === "Admin";

  // Redirect signed-in users away from sign-in page
  if (to.name === "SignIn" && isAuthenticated()) {
    return next({ name: "Dashboard" });
  }

  // Redirect unauthenticated users to sign-in for protected routes
  if (!to.meta?.public && !isAuthenticated()) {
    return next({ name: "SignIn" });
  }

  // SuperAdmin-only routes — show a clear "Access denied" page instead of a silent bounce
  if (to.meta?.superAdminOnly) {
    if (!isSuperAdmin) {
      return next({ name: "AccessDenied" });
    }
  }

  // Admin-only routes (Admin OR SuperAdmin)
  if (to.meta?.adminOnly) {
    if (!isSuperAdmin && !isAdmin) {
      return next({ name: "AccessDenied" });
    }
  }

  next();
});

router.afterEach((to, from, failure) => {
  const settings = appInitialData ?? JSON.parse(localStorage.getItem("allSettings"));

  // Page title: use site title from settings or fall back to default
  const siteTitle = settings?.siteTitle || "Autoshkolla Linda";
  document.title = `${siteTitle} - ${to.meta.title}`;

  // Dynamic favicon: update to API-uploaded favicon when available, else keep static
  const faviconEl = document.getElementById("favicon");
  if (faviconEl) {
    if (settings?.faviconPath) {
      faviconEl.type = "image/x-icon";
      faviconEl.href = import.meta.env.VITE_API_URL + settings.faviconPath;
    } else {
      faviconEl.type = "image/svg+xml";
      faviconEl.href = "/favicon.svg";
    }
  }
});

export default router;
