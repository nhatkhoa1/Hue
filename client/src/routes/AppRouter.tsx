import { Navigate, Route, Routes } from "react-router-dom";
import { AppShell } from "../components/AppShell";
import { ProtectedRoute } from "../components/ProtectedRoute";
import { AdminDashboardPage } from "../pages/admin/AdminDashboardPage";
import { AdminLoginPage } from "../pages/admin/AdminLoginPage";
import { AdminMapPage } from "../pages/admin/AdminMapPage";
import { AdminReportDetailPage } from "../pages/admin/AdminReportDetailPage";
import { AdminReportsPage } from "../pages/admin/AdminReportsPage";
import { HomePage } from "../pages/public/HomePage";
import { PublicMapPage } from "../pages/public/PublicMapPage";
import { SubmitReportPage } from "../pages/public/SubmitReportPage";
import { TrackReportPage } from "../pages/public/TrackReportPage";

export function AppRouter() {
  return (
    <Routes>
      <Route element={<AppShell />}>
        <Route path="/" element={<HomePage />} />
        <Route path="/gui-phan-anh" element={<SubmitReportPage />} />
        <Route path="/tra-cuu" element={<TrackReportPage />} />
        <Route path="/ban-do" element={<PublicMapPage />} />
        <Route path="/admin/dang-nhap" element={<AdminLoginPage />} />
        <Route element={<ProtectedRoute />}>
          <Route path="/admin" element={<AdminDashboardPage />} />
          <Route path="/admin/phan-anh" element={<AdminReportsPage />} />
          <Route path="/admin/phan-anh/:id" element={<AdminReportDetailPage />} />
          <Route path="/admin/ban-do" element={<AdminMapPage />} />
        </Route>
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}
