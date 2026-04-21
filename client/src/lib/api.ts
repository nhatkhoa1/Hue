import type {
  AdminLoginResponse,
  AdminReportDetail,
  AdminReportSummary,
  CreateReportResponse,
  DashboardSummary,
  HotspotPoint,
  MapReportMarker,
  PublicReportDetail,
} from "./types";

const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL?.replace(/\/$/, "") ?? "http://localhost:5000";

async function request<T>(
  path: string,
  init?: RequestInit,
  token?: string | null,
): Promise<T> {
  const headers = new Headers(init?.headers ?? {});
  if (!headers.has("Accept")) {
    headers.set("Accept", "application/json");
  }
  if (token) {
    headers.set("Authorization", `Bearer ${token}`);
  }
  if (!(init?.body instanceof FormData) && !headers.has("Content-Type")) {
    headers.set("Content-Type", "application/json");
  }

  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...init,
    headers,
  });

  if (!response.ok) {
    const payload = await response.text();
    throw new Error(payload || "Yêu cầu thất bại.");
  }

  return response.json() as Promise<T>;
}

export const api = {
  createReport(formData: FormData) {
    return request<CreateReportResponse>("/api/public/reports", {
      method: "POST",
      body: formData,
    });
  },
  trackReport(trackingCode: string, phone: string) {
    return request<PublicReportDetail>("/api/public/reports/track", {
      method: "POST",
      body: JSON.stringify({ trackingCode, phone }),
    });
  },
  fetchPublicMarkers() {
    return request<MapReportMarker[]>("/api/public/map/reports");
  },
  fetchHotspots() {
    return request<HotspotPoint[]>("/api/public/map/hotspots");
  },
  adminLogin(username: string, password: string) {
    return request<AdminLoginResponse>("/api/admin/auth/login", {
      method: "POST",
      body: JSON.stringify({ username, password }),
    });
  },
  fetchDashboardSummary(token: string) {
    return request<DashboardSummary>("/api/admin/dashboard/summary", undefined, token);
  },
  fetchAdminReports(token: string) {
    return request<AdminReportSummary[]>("/api/admin/reports", undefined, token);
  },
  fetchAdminReportDetail(token: string, reportId: string) {
    return request<AdminReportDetail>(`/api/admin/reports/${reportId}`, undefined, token);
  },
  updateAdminReportStatus(token: string, reportId: string, status: string, note?: string) {
    return request<AdminReportDetail>(
      `/api/admin/reports/${reportId}/status`,
      {
        method: "PATCH",
        body: JSON.stringify({ status, note }),
      },
      token,
    );
  },
  assignAdminReport(token: string, reportId: string, note?: string) {
    return request<AdminReportDetail>(
      `/api/admin/reports/${reportId}/assign`,
      {
        method: "PATCH",
        body: JSON.stringify({ note }),
      },
      token,
    );
  },
};
