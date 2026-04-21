import { useMutation } from "@tanstack/react-query";
import { Alert, Button, Card, Form, Input, Space, Typography } from "antd";
import { useNavigate } from "react-router-dom";
import { api } from "../../lib/api";
import { useAuth } from "../../hooks/useAuth";

export function AdminLoginPage() {
  const navigate = useNavigate();
  const { login } = useAuth();
  const mutation = useMutation({
    mutationFn: (values: { username: string; password: string }) =>
      api.adminLogin(values.username, values.password),
    onSuccess: (response) => {
      login(response);
      navigate("/admin");
    },
  });

  return (
    <div className="centered-page">
      <Card className="panel-card login-card">
        <Space direction="vertical" size={16} className="page-stack">
          <Typography.Title level={2}>Khu vực cán bộ</Typography.Title>
          <Typography.Paragraph>
            Đăng nhập để xem dashboard, phân công và cập nhật trạng thái phản ánh.
          </Typography.Paragraph>
          {mutation.isError ? (
            <Alert type="error" showIcon message="Đăng nhập thất bại" description={mutation.error.message} />
          ) : null}
          <Form layout="vertical" onFinish={(values) => mutation.mutate(values)}>
            <Form.Item name="username" label="Tài khoản" rules={[{ required: true }]}>
              <Input placeholder="admin" />
            </Form.Item>
            <Form.Item name="password" label="Mật khẩu" rules={[{ required: true }]}>
              <Input.Password placeholder="••••••••" />
            </Form.Item>
            <Button htmlType="submit" type="primary" block loading={mutation.isPending}>
              Đăng nhập
            </Button>
          </Form>
        </Space>
      </Card>
    </div>
  );
}
