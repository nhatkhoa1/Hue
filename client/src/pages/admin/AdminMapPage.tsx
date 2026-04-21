import { useQuery } from "@tanstack/react-query";
import { Space, Typography } from "antd";
import { MapView } from "../../components/MapView";
import { api } from "../../lib/api";

export function AdminMapPage() {
  const markersQuery = useQuery({
    queryKey: ["admin-map-markers"],
    queryFn: () => api.fetchPublicMarkers(),
  });
  const hotspotsQuery = useQuery({
    queryKey: ["admin-map-hotspots"],
    queryFn: () => api.fetchHotspots(),
  });

  return (
    <Space direction="vertical" size={24} className="page-stack">
      <Typography.Title level={2}>Bản đồ quản trị</Typography.Title>
      <Typography.Paragraph>
        Sử dụng để nhìn nhanh nơi tập trung phản ánh và điều phối nguồn lực xử lý.
      </Typography.Paragraph>
      <MapView
        markers={markersQuery.data ?? []}
        hotspots={hotspotsQuery.data ?? []}
        showHeatmap
        height={640}
      />
    </Space>
  );
}
