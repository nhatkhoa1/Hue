import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import {
  Button,
  Card,
  Descriptions,
  Divider,
  Space,
  Timeline,
  Typography,
  message,
} from "antd";
import dayjs from "dayjs";
import { useNavigate, useParams } from "react-router-dom";
import { api } from "../../lib/api";
import { useAuth } from "../../hooks/useAuth";

export function AdminReportDetailPage() {
  const { id } = useParams<{ id: string }>();
  const { auth } = useAuth();
  const navigate = useNavigate();
  const queryClient = useQueryClient();

  const detailQuery = useQuery({
    queryKey: ["admin-report-detail", id],
    queryFn: () => api.fetchAdminReportDetail(auth!.accessToken, id!),
    enabled: Boolean(auth?.accessToken && id),
  });

  const refresh = async () => {
    await queryClient.invalidateQueries({ queryKey: ["admin-report-detail", id] });
    await queryClient.invalidateQueries({ queryKey: ["admin-reports"] });
    await queryClient.invalidateQueries({ queryKey: ["admin-dashboard"] });
  };

  const statusMutation = useMutation({
    mutationFn: (status: string) => api.updateAdminReportStatus(auth!.accessToken, id!, status),
    onSuccess: async () => {
      message.success("Đã cập nhật trạng thái.");
      await refresh();
    },
  });

  const assignMutation = useMutation({
    mutationFn: () => api.assignAdminReport(auth!.accessToken, id!, "Tự nhận xử lý từ dashboard"),
    onSuccess: async () => {
      message.success("Đã phân công phản ánh cho tài khoản hiện tại.");
      await refresh();
    },
  });

  const detail = detailQuery.data;

  return (
    <Space direction="vertical" size={24} className="page-stack">
      <Button onClick={() => navigate("/admin/phan-anh")}>Quay lại danh sách</Button>
      <Card className="panel-card">
        <Space direction="vertical" size={16} className="page-stack">
          <Typography.Title level={2}>{detail?.title}</Typography.Title>
          <Descriptions column={2}>
            <Descriptions.Item label="Mã tra cứu">{detail?.trackingCode}</Descriptions.Item>
            <Descriptions.Item label="Người gửi">{detail?.reporterName}</Descriptions.Item>
            <Descriptions.Item label="Số điện thoại">{detail?.reporterPhone}</Descriptions.Item>
            <Descriptions.Item label="Trạng thái">{detail?.status}</Descriptions.Item>
            <Descriptions.Item label="Danh mục">{detail?.categoryName ?? "Chưa phân loại"}</Descriptions.Item>
            <Descriptions.Item label="AI">{detail?.classificationState}</Descriptions.Item>
            <Descriptions.Item label="Địa chỉ" span={2}>
              {detail?.addressText}, {detail?.wardName}, {detail?.districtName}
            </Descriptions.Item>
          </Descriptions>
          <Typography.Paragraph>{detail?.description}</Typography.Paragraph>
          <Space wrap>
            <Button onClick={() => assignMutation.mutate()} loading={assignMutation.isPending}>
              Tự nhận xử lý
            </Button>
            <Button
              type="primary"
              onClick={() => statusMutation.mutate("DangXuLy")}
              loading={statusMutation.isPending}
            >
              Chuyển sang Đang xử lý
            </Button>
            <Button onClick={() => statusMutation.mutate("HoanThanh")} loading={statusMutation.isPending}>
              Đánh dấu Hoàn thành
            </Button>
            <Button danger onClick={() => statusMutation.mutate("TuChoi")} loading={statusMutation.isPending}>
              Từ chối
            </Button>
          </Space>
          <Divider />
          <Typography.Title level={4}>Lịch sử xử lý</Typography.Title>
          <Timeline
            items={(detail?.statusHistories ?? []).map((item) => ({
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
        </Space>
      </Card>
    </Space>
  );
}
