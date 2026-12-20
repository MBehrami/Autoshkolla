import axios from "axios";

// Local dev API URL (see AdminApi/Program.cs -> UseUrls in Development).
const DEFAULT_API_URL = "http://localhost:5002";

// Resolve the backend base URL once from the centralized env variable.
// Falls back to the local dev API so requests never end up as
// ".../undefined/api/..." when VITE_API_URL is unset.
const rawApiUrl = (import.meta.env.VITE_API_URL || "").trim();

// Startup validation: fail loud (in console) instead of silently building
// requests against an undefined / malformed API URL.
function resolveBaseUrl() {
  if (!rawApiUrl) {
    console.warn(
      `[API] VITE_API_URL is not set. Falling back to ${DEFAULT_API_URL}. ` +
        `Create AdminClient/.env(.development|.production) with VITE_API_URL.`
    );
    return DEFAULT_API_URL;
  }
  try {
    // Throws for malformed URLs (e.g. "localhost:5002" without a scheme).
    // eslint-disable-next-line no-new
    new URL(rawApiUrl);
  } catch {
    console.error(
      `[API] VITE_API_URL is invalid: "${rawApiUrl}". ` +
        `It must be an absolute URL like "http://localhost:5002". ` +
        `Falling back to ${DEFAULT_API_URL}.`
    );
    return DEFAULT_API_URL;
  }
  // Normalize: strip a single trailing slash so `${BASE_URL}/api/...` is clean.
  return rawApiUrl.replace(/\/$/, "");
}

export const BASE_URL = resolveBaseUrl();

const API = axios.create({ baseURL: BASE_URL });

API.interceptors.request.use((req) => {
  try {
    const raw = localStorage.getItem("profile");
    if (raw) {
      const profile = JSON.parse(raw);
      if (profile?.token) {
        req.headers.Authorization = `Bearer ${profile.token}`;
      }
    }
  } catch {
    localStorage.removeItem("profile");
  }
  return req;
});

export default API;
