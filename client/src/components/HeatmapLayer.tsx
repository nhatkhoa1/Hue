import { useEffect } from "react";
import { useMap } from "react-leaflet";
import L from "leaflet";
import "leaflet.heat";
import type { HotspotPoint } from "../lib/types";

interface HeatmapLayerProps {
  points: HotspotPoint[];
}

export function HeatmapLayer({ points }: HeatmapLayerProps) {
  const map = useMap();

  useEffect(() => {
    if (points.length === 0) {
      return undefined;
    }

    const heatLayer = (L as typeof L & {
      heatLayer: (value: Array<[number, number, number]>, options: Record<string, unknown>) => L.Layer;
    }).heatLayer(
      points.map((point) => [point.latitude, point.longitude, Math.min(point.totalReports / 10, 1)]),
      {
        radius: 30,
        blur: 24,
        maxZoom: 16,
        gradient: {
          0.2: "#ffe38b",
          0.5: "#ff8c42",
          0.8: "#df4a2c",
          1.0: "#7f1d1d",
        },
      },
    );

    heatLayer.addTo(map);

    return () => {
      map.removeLayer(heatLayer);
    };
  }, [map, points]);

  return null;
}
