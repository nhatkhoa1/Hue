import { Navigate, Outlet, useLocation } from "react-router-dom";
import { useAuth } from "../hooks/useAuth";

export function ProtectedRoute() {
  const location = useLocation();
  const { auth } = useAuth();

  if (!auth) {
    return <Navigate to="/admin/dang-nhap" replace state={{ from: location }} />;
  }

  return <Outlet />;
}
