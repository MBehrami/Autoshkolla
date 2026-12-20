import { createRouter, createWebHistory } from "vue-router";
import { BASE_URL } from "@/store/API";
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
    meta: { title: "Sign In", public: true },
  },
  { path: "/dashboard", name: "Dashboard", component: Dashboard },
  {
    path: "/password-change",
    name: "PasswordChange",
    component: PasswordChange,
  },
  { path: "/profile", name: "Profile", component: Profile },

  // ─── System pages (SuperAdmin only) ───
  { path: "/settings", name: "AppSettings", component: AppSettings, meta: { superAdminOnly: true } },
  { path: "/error-log", name: "ErrorLog", component: ErrorLog, meta: { superAdminOnly: true } },
  { path: "/browse-log", name: "BrowseLog", component: BrowseLog, meta: { superAdminOnly: true } },
  { path: "/menu", name: "Menus", component: Menus, meta: { superAdminOnly: true } },
  { path: "/menu-group", name: "MenuGroup", component: MenuGroup, meta: { superAdminOnly: true } },
  { path: "/users", name: "Users", component: Users, meta: { superAdminOnly: true } },
  { path: "/user-role", name: "UserRole", component: UserRole, meta: { superAdminOnly: true } },

  // ─── Admin + SuperAdmin pages ───
  {
    path: "/driving-sessions",
    name: "DrivingSessions",
    component: DrivingSessions,
    meta: { adminOnly: true },
  },
  {
    path: "/daily-report",
    name: "DailyReport",
    component: DailyReport,
    meta: { adminOnly: true },
  },

  // ─── E-Testimi Management (Admin + SuperAdmin) ───
  {
    path: "/etestimi/candidate-accounts",
    name: "CandidateAccounts",
    component: CandidateAccounts,
    meta: { adminOnly: true },
  },
  {
    path: "/etestimi/exams",
    name: "ExamManagement",
    component: ExamManagement,
    meta: { adminOnly: true },
  },

  // ─── Additional Lessons (Admin + SuperAdmin) ───
  {
    path: "/additional-lessons",
    name: "AdditionalLessons",
    component: AdditionalLessons,
    meta: { adminOnly: true },
  },

  // ─── General pages ───
  { path: "/errors", name: "OtherError", component: OtherError, meta: { public: true } },
  { path: "/access-denied", name: "AccessDenied", component: AccessDenied },
  { path: "/candidates", name: "Candidates", component: Candidates },
  { path: "/candidates/:id", name: "CandidateView", component: CandidateView, props: true },
  { path: "/candidates/:id/edit", name: "CandidateEdit", component: CandidateEdit, props: true },
  { path: "/instructors", name: "Instructors", component: Instructors, meta: { adminOnly: true } },
  { path: "/vehicles", name: "Vehicles", component: Vehicles, meta: { adminOnly: true } },
  { path: "/vehicle-fuel", name: "VehicleFuel", component: VehicleFuel },
  { path: "/vehicle-services", name: "VehicleServices", component: VehicleServices, meta: { adminOnly: true } },
  { path: "/schedules", name: "Schedules", component: Schedules },
  {
    path: "/password-reset/:ref",
    name: "ResetPassword",
    component: ResetPassword,
    meta: { public: true },
  },
  { path: "/:pathMatch(.*)*", name: "NotFound", component: NotFound },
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
  document.title = `${siteTitle} - ${to.name}`;

  // Dynamic favicon: update to API-uploaded favicon when available, else keep static
  const faviconEl = document.getElementById("favicon");
  if (faviconEl) {
    if (settings?.faviconPath) {
      faviconEl.type = "image/x-icon";
      faviconEl.href = BASE_URL + settings.faviconPath;
    } else {
      faviconEl.type = "image/svg+xml";
      faviconEl.href = "/favicon.svg";
    }
  }
});

export default router;
