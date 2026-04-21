import { useQuery } from "@tanstack/react-query";
import { Card, Col, Row, Space, Typography } from "antd";
import { MapView } from "../../components/MapView";
import { api } from "../../lib/api";

export function PublicMapPage() {
  const markersQuery = useQuery({
    queryKey: ["public-map-markers"],
    queryFn: () => api.fetchPublicMarkers(),
  });
  const hotspotsQuery = useQuery({
    queryKey: ["public-map-hotspots"],
    queryFn: () => api.fetchHotspots(),
  });

  return (
    <Space direction="vertical" size={24} className="page-stack">
      <Row gutter={[16, 16]}>
        <Col xs={24} md={8}>
          <Card className="panel-card">
            <Typography.Title level={4}>Marker phản ánh</Typography.Title>
            <Typography.Paragraph>
              Hiển thị phản ánh theo vị trí thực tế và trạng thái công khai.
            </Typography.Paragraph>
          </Card>
        </Col>
        <Col xs={24} md={8}>
          <Card className="panel-card">
            <Typography.Title level={4}>Heatmap khu vực</Typography.Title>
            <Typography.Paragraph>
              Cụm màu nóng phản ánh nơi phát sinh nhiều vấn đề.
            </Typography.Paragraph>
          </Card>
        </Col>
        <Col xs={24} md={8}>
          <Card className="panel-card accent-card">
            <Typography.Title level={4}>Giấu thông tin cá nhân</Typography.Title>
            <Typography.Paragraph>
              Bản đồ công khai chỉ hiển thị dữ liệu hiện trường và không để lộ số điện thoại.
            </Typography.Paragraph>
          </Card>
        </Col>
      </Row>
      <MapView
        markers={markersQuery.data ?? []}
        hotspots={hotspotsQuery.data ?? []}
        showHeatmap
        height={620}
      />
    </Space>
  );
}
