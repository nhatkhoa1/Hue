import { useQuery } from "@tanstack/react-query";
import { Card, Input, Space, Table, Tag, Typography } from "antd";
import { useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { api } from "../../lib/api";
import { useAuth } from "../../hooks/useAuth";

export function AdminReportsPage() {
  const { auth } = useAuth();
  const [search, setSearch] = useState("");

  const reportsQuery = useQuery({
    queryKey: ["admin-reports"],
    queryFn: () => api.fetchAdminReports(auth!.accessToken),
    enabled: Boolean(auth?.accessToken),
  });

  const filteredData = useMemo(() => {
    const reports = reportsQuery.data ?? [];
    if (!search.trim()) {
      return reports;
    }

    return reports.filter((item) =>
      [item.title, item.trackingCode, item.reporterName].some((value) =>
        value.toLowerCase().includes(search.toLowerCase()),
      ),
    );
  }, [reportsQuery.data, search]);

  return (
    <Card className="panel-card">
      <Space direction="vertical" size={16} className="page-stack">
        <Typography.Title level={2}>Danh sách phản ánh</Typography.Title>
        <Input.Search
          placeholder="Tìm theo tiêu đề, mã tra cứu hoặc người gửi"
          allowClear
          onSearch={setSearch}
          onChange={(event) => setSearch(event.target.value)}
        />
        <Table
          rowKey="id"
          dataSource={filteredData}
          columns={[
            {
              title: "Phản ánh",
              render: (_value, record) => (
                <div>
                  <Link to={`/admin/phan-anh/${record.id}`}>{record.title}</Link>
                  <div>{record.trackingCode}</div>
                </div>
              ),
            },
            { title: "Người gửi", dataIndex: "reporterName" },
            { title: "Trạng thái", dataIndex: "status", render: (value) => <Tag>{value}</Tag> },
            {
              title: "AI",
              render: (_value, record) =>
                record.needsReview ? <Tag color="orange">Cần rà soát</Tag> : record.classificationState,
            },
            { title: "Khu vực", render: (_value, record) => `${record.wardName}, ${record.districtName}` },
          ]}
        />
      </Space>
    </Card>
  );
}
