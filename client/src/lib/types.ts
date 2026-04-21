export interface CreateReportResponse {
  id: string;
  trackingCode: string;
  status: string;
  classificationState: string;
  needsReview: boolean;
  createdAtUtc: string;
}

export interface ReportAttachment {
  fileName: string;
  url: string;
  contentType: string;
  sizeBytes: number;
}

export interface ReportStatusHistory {
  status: string;
  note?: string | null;
  updatedByName: string;
  isSystemGenerated: boolean;
  createdAtUtc: string;
}

export interface PublicReportDetail {
  trackingCode: string;
  title: string;
  description: string;
  status: string;
  categoryName?: string | null;
  classificationState: string;
  needsReview: boolean;
  aiConfidence?: number | null;
  addressText: string;
  wardName: string;
  districtName: string;
  latitude: number;
  longitude: number;
  createdAtUtc: string;
  updatedAtUtc: string;
  attachments: ReportAttachment[];
  statusHistories: ReportStatusHistory[];
}

export interface MapReportMarker {
  id: string;
  trackingCode: string;
  title: string;
  categoryName?: string | null;
  status: string;
  wardName: string;
  districtName: string;
  latitude: number;
  longitude: number;
  createdAtUtc: string;
}

export interface HotspotPoint {
  districtName: string;
  wardName: string;
  latitude: number;
  longitude: number;
  totalReports: number;
  topCategory?: string | null;
}

export interface AdminUser {
  id: string;
  fullName: string;
  username: string;
  role: string;
}

export interface AdminLoginResponse {
  accessToken: string;
  expiresAtUtc: string;
  user: AdminUser;
}

export interface AdminReportSummary {
  id: string;
  trackingCode: string;
  title: string;
  status: string;
  categoryName?: string | null;
  classificationState: string;
  needsReview: boolean;
  reporterName: string;
  districtName: string;
  wardName: string;
  assigneeName?: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
}

export interface AdminReportAssignment {
  assigneeId: string;
  assigneeName: string;
  note?: string | null;
  assignedAtUtc: string;
}

export interface AdminReportDetail {
  id: string;
  trackingCode: string;
  title: string;
  description: string;
  reporterName: string;
  reporterPhone: string;
  status: string;
  categoryName?: string | null;
  classificationState: string;
  needsReview: boolean;
  aiConfidence?: number | null;
  addressText: string;
  wardName: string;
  districtName: string;
  latitude: number;
  longitude: number;
  resolutionNote?: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
  attachments: ReportAttachment[];
  statusHistories: ReportStatusHistory[];
  assignments: AdminReportAssignment[];
}

export interface DashboardMetric {
  label: string;
  count: number;
}

export interface DistrictHeat {
  districtName: string;
  wardName: string;
  count: number;
}

export interface DashboardSummary {
  statusCounts: DashboardMetric[];
  categoryCounts: DashboardMetric[];
  districtCounts: DistrictHeat[];
  pendingReviewCount: number;
  recentReports: AdminReportSummary[];
}
