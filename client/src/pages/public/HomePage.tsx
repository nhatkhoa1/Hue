import { useQuery } from "@tanstack/react-query";
import { Button, Card, Col, Row, Space, Statistic, Tag, Typography } from "antd";
import { Link } from "react-router-dom";
import { api } from "../../lib/api";
import { MapView } from "../../components/MapView";

export function HomePage() {
  const markersQuery = useQuery({
    queryKey: ["public-markers"],
    queryFn: () => api.fetchPublicMarkers(),
  });

  const hotspotsQuery = useQuery({
    queryKey: ["hotspots"],
    queryFn: () => api.fetchHotspots(),
  });

  const markers = markersQuery.data ?? [];
  const hotspots = hotspotsQuery.data ?? [];

  return (
    <Space direction="vertical" size={24} className="page-stack">
      <section className="hero-section">
        <div>
          <Tag color="cyan">Hue Resolve</Tag>
          <Typography.Title>
            Nơi tiếp nhận phản ánh hiện trường nhanh, minh bạch và có theo dõi tiến độ.
          </Typography.Title>
          <Typography.Paragraph className="hero-copy">
            Người dân gửi phản ánh ngay trên web, hệ thống tự phân loại bằng AI, cán bộ xử lý
            trên dashboard riêng và bản đồ công khai hiển thị điểm nóng theo khu vực.
          </Typography.Paragraph>
          <Space wrap>
            <Button type="primary" size="large">
              <Link to="/gui-phan-anh">Gửi phản ánh ngay</Link>
            </Button>
            <Button size="large">
              <Link to="/tra-cuu">Tra cứu tiến độ</Link>
            </Button>
          </Space>
        </div>
        <div className="hero-panel">
          <Statistic title="Phản ánh công khai" value={markers.length} />
          <Statistic title="Điểm nóng khu vực" value={hotspots.length} />
          <Tag color="orange">AI phân loại tự động</Tag>
          <Tag color="green">Tra cứu bằng mã + số điện thoại</Tag>
        </div>
      </section>

      <Row gutter={[16, 16]}>
        <Col xs={24} md={8}>
          <Card className="panel-card">
            <Typography.Title level={4}>1. Gửi phản ánh</Typography.Title>
            <Typography.Paragraph>
              Nhập mô tả, vị trí, thông tin liên hệ và hình ảnh hiện trường.
            </Typography.Paragraph>
          </Card>
        </Col>
        <Col xs={24} md={8}>
          <Card className="panel-card">
            <Typography.Title level={4}>2. AI phân loại</Typography.Title>
            <Typography.Paragraph>
              Hệ thống tự gợi ý nhóm vấn đề để cán bộ xử lý nhanh hơn.
            </Typography.Paragraph>
          </Card>
        </Col>
        <Col xs={24} md={8}>
          <Card className="panel-card">
            <Typography.Title level={4}>3. Theo dõi tiến độ</Typography.Title>
            <Typography.Paragraph>
              Tra cứu lịch sử xử lý từng phản ánh và xem bản đồ điểm nóng.
            </Typography.Paragraph>
          </Card>
        </Col>
      </Row>

      <MapView markers={markers} hotspots={hotspots} showHeatmap />
    </Space>
  );
}
