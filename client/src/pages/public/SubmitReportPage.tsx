import { useMutation } from "@tanstack/react-query";
import {
  Alert,
  Button,
  Card,
  Col,
  Form,
  Input,
  InputNumber,
  Row,
  Space,
  Typography,
  Upload,
  message,
} from "antd";
import type { UploadFile } from "antd/es/upload/interface";
import { useMemo, useState } from "react";
import { api } from "../../lib/api";

interface SubmitFormValues {
  title: string;
  description: string;
  reporterName: string;
  reporterPhone: string;
  addressText: string;
  wardName: string;
  districtName: string;
  latitude: number;
  longitude: number;
}

export function SubmitReportPage() {
  const [form] = Form.useForm<SubmitFormValues>();
  const [files, setFiles] = useState<UploadFile[]>([]);

  const mutation = useMutation({
    mutationFn: async (values: SubmitFormValues) => {
      const formData = new FormData();
      Object.entries(values).forEach(([key, value]) => {
        formData.append(key, String(value));
      });
      files.forEach((file) => {
        if (file.originFileObj) {
          formData.append("attachments", file.originFileObj);
        }
      });

      return api.createReport(formData);
    },
    onSuccess: (response) => {
      message.success("Đã gửi phản ánh thành công.");
      form.resetFields();
      setFiles([]);
      message.info(`Mã tra cứu của bạn là ${response.trackingCode}.`);
    },
  });

  const tip = useMemo(
    () =>
      "Gợi ý: điền đúng phường/xã và toạ độ để bản đồ điểm nóng phản ánh chính xác hơn. Tối đa 5 ảnh JPG, PNG hoặc WEBP.",
    [],
  );

  return (
    <Row gutter={[24, 24]}>
      <Col xs={24} lg={16}>
        <Card className="panel-card">
          <Typography.Title level={2}>Gửi phản ánh hiện trường</Typography.Title>
          <Typography.Paragraph>{tip}</Typography.Paragraph>

          {mutation.data ? (
            <Alert
              type="success"
              showIcon
              className="result-alert"
              message={`Mã tra cứu: ${mutation.data.trackingCode}`}
              description="Giữ lại mã này và số điện thoại để theo dõi tiến độ xử lý."
            />
          ) : null}

          <Form
            form={form}
            layout="vertical"
            onFinish={(values) => mutation.mutate(values)}
            initialValues={{
              districtName: "Thành phố Huế",
              latitude: 16.4637,
              longitude: 107.5909,
            }}
          >
            <Row gutter={16}>
              <Col xs={24} md={12}>
                <Form.Item name="title" label="Tiêu đề" rules={[{ required: true }]}>
                  <Input placeholder="Ví dụ: Cống thoát nước bị vỡ trước trường học" />
                </Form.Item>
              </Col>
              <Col xs={24} md={12}>
                <Form.Item name="reporterName" label="Người gửi" rules={[{ required: true }]}>
                  <Input placeholder="Họ và tên" />
                </Form.Item>
              </Col>
            </Row>
            <Form.Item name="description" label="Mô tả chi tiết" rules={[{ required: true }]}>
              <Input.TextArea rows={6} placeholder="Mô tả hiện trường, thời gian, ảnh hưởng..." />
            </Form.Item>
            <Row gutter={16}>
              <Col xs={24} md={12}>
                <Form.Item
                  name="reporterPhone"
                  label="Số điện thoại"
                  rules={[{ required: true }]}
                >
                  <Input placeholder="09xxxxxxxx" />
                </Form.Item>
              </Col>
              <Col xs={24} md={12}>
                <Form.Item name="addressText" label="Địa chỉ cụ thể" rules={[{ required: true }]}>
                  <Input placeholder="Số nhà, đường, mốc nhận diện" />
                </Form.Item>
              </Col>
            </Row>
            <Row gutter={16}>
              <Col xs={24} md={12}>
                <Form.Item name="wardName" label="Phường/Xã" rules={[{ required: true }]}>
                  <Input placeholder="Vĩnh Ninh" />
                </Form.Item>
              </Col>
              <Col xs={24} md={12}>
                <Form.Item name="districtName" label="Quận/Huyện" rules={[{ required: true }]}>
                  <Input />
                </Form.Item>
              </Col>
            </Row>
            <Row gutter={16}>
              <Col xs={24} md={12}>
                <Form.Item name="latitude" label="Vĩ độ" rules={[{ required: true }]}>
                  <InputNumber className="w-full" precision={6} />
                </Form.Item>
              </Col>
              <Col xs={24} md={12}>
                <Form.Item name="longitude" label="Kinh độ" rules={[{ required: true }]}>
                  <InputNumber className="w-full" precision={6} />
                </Form.Item>
              </Col>
            </Row>
            <Form.Item label="Ảnh hiện trường">
              <Upload
                multiple
                beforeUpload={() => false}
                fileList={files}
                onChange={({ fileList }) => setFiles(fileList.slice(0, 5))}
                accept=".jpg,.jpeg,.png,.webp"
              >
                <Button>Chọn ảnh</Button>
              </Upload>
            </Form.Item>
            <Button htmlType="submit" type="primary" size="large" loading={mutation.isPending}>
              Gửi phản ánh
            </Button>
          </Form>
        </Card>
      </Col>
      <Col xs={24} lg={8}>
        <Space direction="vertical" className="page-stack">
          <Card className="panel-card accent-card">
            <Typography.Title level={4}>Sau khi gửi</Typography.Title>
            <Typography.Paragraph>
              Hệ thống sinh mã tra cứu, lưu lịch sử tiếp nhận và đưa phản ánh vào hàng đợi AI.
            </Typography.Paragraph>
          </Card>
          <Card className="panel-card">
            <Typography.Title level={4}>Luồng xử lý</Typography.Title>
            <Typography.Paragraph>
              Tiếp nhận → Đang xử lý → Hoàn thành hoặc Từ chối.
            </Typography.Paragraph>
          </Card>
        </Space>
      </Col>
    </Row>
  );
}
