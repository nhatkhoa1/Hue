import { useMutation } from "@tanstack/react-query";
import { Alert, Button, Card, Form, Input, Space, Timeline, Typography } from "antd";
import dayjs from "dayjs";
import { api } from "../../lib/api";

export function TrackReportPage() {
  const [form] = Form.useForm<{ trackingCode: string; phone: string }>();
  const mutation = useMutation({
    mutationFn: (values: { trackingCode: string; phone: string }) =>
      api.trackReport(values.trackingCode, values.phone),
  });

  return (
    <Space direction="vertical" size={24} className="page-stack">
      <Card className="panel-card">
        <Typography.Title level={2}>Tra cứu phản ánh</Typography.Title>
        <Typography.Paragraph>
          Nhập mã tra cứu và số điện thoại đã dùng lúc gửi phản ánh.
        </Typography.Paragraph>
        <Form form={form} layout="vertical" onFinish={(values) => mutation.mutate(values)}>
          <Form.Item name="trackingCode" label="Mã tra cứu" rules={[{ required: true }]}>
            <Input placeholder="HR-202604-123456" />
          </Form.Item>
          <Form.Item name="phone" label="Số điện thoại" rules={[{ required: true }]}>
            <Input placeholder="09xxxxxxxx" />
          </Form.Item>
          <Button htmlType="submit" type="primary" loading={mutation.isPending}>
            Tra cứu
          </Button>
        </Form>
      </Card>

      {mutation.isError ? (
        <Alert
          type="error"
          showIcon
          message="Không tra cứu được phản ánh"
          description={mutation.error.message}
        />
      ) : null}

      {mutation.data ? (
        <Card className="panel-card">
          <Typography.Title level={3}>{mutation.data.title}</Typography.Title>
          <Typography.Paragraph>{mutation.data.description}</Typography.Paragraph>
          <Space wrap>
            <span className="status-chip">{mutation.data.status}</span>
            <span className="status-chip subtle">{mutation.data.categoryName ?? "Chưa phân loại"}</span>
            <span className="status-chip subtle">{mutation.data.classificationState}</span>
          </Space>
          <Typography.Paragraph className="detail-line">
            {mutation.data.addressText}, {mutation.data.wardName}, {mutation.data.districtName}
          </Typography.Paragraph>
          <Timeline
            items={mutation.data.statusHistories.map((item) => ({
              color: item.isSystemGenerated ? "blue" : "green",
              children: (
                <div>
                  <strong>{item.status}</strong>
                  <div>{item.note}</div>
                  <small>
                    {item.updatedByName} · {dayjs(item.createdAtUtc).format("DD/MM/YYYY HH:mm")}
                  </small>
                </div>
              ),
            }))}
          />
        </Card>
      ) : null}
    </Space>
  );
}
