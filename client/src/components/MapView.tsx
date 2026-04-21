import { MapContainer, Marker, Popup, TileLayer } from "react-leaflet";
import { Card, Empty, List, Tag } from "antd";
import type { HotspotPoint, MapReportMarker } from "../lib/types";
import { HeatmapLayer } from "./HeatmapLayer";

interface MapViewProps {
  markers: MapReportMarker[];
  hotspots?: HotspotPoint[];
  showHeatmap?: boolean;
  height?: number;
}

const HUE_CENTER: [number, number] = [16.4637, 107.5909];

export function MapView({
  markers,
  hotspots = [],
  showHeatmap = false,
  height = 520,
}: MapViewProps) {
  return (
    <Card className="panel-card">
      {markers.length === 0 && hotspots.length === 0 ? (
        <Empty description="Chưa có dữ liệu bản đồ." />
      ) : (
        <div className="map-layout">
          <div className="map-wrap" style={{ height }}>
            <MapContainer center={HUE_CENTER} zoom={13} scrollWheelZoom className="leaflet-map">
              <TileLayer
                attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
                url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
              />
              {markers.map((marker) => (
                <Marker key={marker.id} position={[marker.latitude, marker.longitude]}>
                  <Popup>
                    <strong>{marker.title}</strong>
                    <div>{marker.categoryName ?? "Chưa phân loại"}</div>
                    <div>
                      {marker.wardName}, {marker.districtName}
                    </div>
                    <Tag color="processing">{marker.status}</Tag>
                  </Popup>
                </Marker>
              ))}
              {showHeatmap ? <HeatmapLayer points={hotspots} /> : null}
            </MapContainer>
          </div>
          <div className="map-summary">
            <List
              size="small"
              header="Điểm nóng nổi bật"
              dataSource={hotspots.slice(0, 8)}
              renderItem={(item) => (
                <List.Item>
                  <div>
                    <strong>{item.wardName}</strong>
                    <div>{item.districtName}</div>
                  </div>
                  <div className="heat-pill">{item.totalReports} phản ánh</div>
                </List.Item>
              )}
            />
          </div>
        </div>
      )}
    </Card>
  );
}
