import { Layout, Menu, Space, Typography, Button } from "antd";
import { Link, Outlet, useLocation, useNavigate } from "react-router-dom";
import { useAuth } from "../hooks/useAuth";

const publicItems = [
  { key: "/", label: <Link to="/">Trang chủ</Link> },
  { key: "/gui-phan-anh", label: <Link to="/gui-phan-anh">Gửi phản ánh</Link> },
  { key: "/tra-cuu", label: <Link to="/tra-cuu">Tra cứu</Link> },
  { key: "/ban-do", label: <Link to="/ban-do">Bản đồ</Link> },
];

const adminItems = [
  { key: "/admin", label: <Link to="/admin">Tổng quan</Link> },
  { key: "/admin/phan-anh", label: <Link to="/admin/phan-anh">Phản ánh</Link> },
  { key: "/admin/ban-do", label: <Link to="/admin/ban-do">Bản đồ quản trị</Link> },
];

export function AppShell() {
  const location = useLocation();
  const navigate = useNavigate();
  const { auth, logout } = useAuth();
  const isAdminRoute = location.pathname.startsWith("/admin") && !location.pathname.startsWith("/admin/dang-nhap");

  return (
    <Layout className="app-layout">
      <Layout.Header className="app-header">
        <div className="brand">
          <div className="brand-mark">HR</div>
          <div>
            <Typography.Title level={4} className="brand-title">
              Hue Resolve
            </Typography.Title>
            <Typography.Text className="brand-subtitle">
              Tiếp nhận phản ánh hiện trường thông minh
            </Typography.Text>
          </div>
        </div>
        <Menu
          mode="horizontal"
          selectable={false}
          items={isAdminRoute ? adminItems : publicItems}
          className="top-menu"
        />
        <Space>
          {auth ? (
            <>
              <Typography.Text>{auth.user.fullName}</Typography.Text>
              <Button
                onClick={() => {
                  logout();
                  navigate("/admin/dang-nhap");
                }}
              >
                Đăng xuất
              </Button>
            </>
          ) : (
            <Button type="primary">
              <Link to="/admin/dang-nhap">Khu vực cán bộ</Link>
            </Button>
          )}
        </Space>
      </Layout.Header>
      <Layout.Content className="app-content">
        <Outlet />
      </Layout.Content>
    </Layout>
  );
}
