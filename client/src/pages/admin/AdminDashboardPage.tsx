import { useQuery } from "@tanstack/react-query";
import { Card, Col, List, Row, Statistic, Table, Tag, Typography } from "antd";
import { Link } from "react-router-dom";
import { api } from "../../lib/api";
import { useAuth } from "../../hooks/useAuth";

export function AdminDashboardPage() {
  const { auth } = useAuth();
  const summaryQuery = useQuery({
    queryKey: ["admin-dashboard"],
    queryFn: () => api.fetchDashboardSummary(auth!.accessToken),
    enabled: Boolean(auth?.accessToken),
  });

  const summary = summaryQuery.data;

  return (
    <div className="page-stack">
      <Row gutter={[16, 16]}>
        <Col xs={24} md={8}>
          <Card className="panel-card">
            <Statistic title="Cần rà soát AI" value={summary?.pendingReviewCount ?? 0} />
          </Card>
        </Col>
        {summary?.statusCounts.slice(0, 2).map((item) => (
          <Col xs={24} md={8} key={item.label}>
            <Card className="panel-card">
              <Statistic title={item.label} value={item.count} />
            </Card>
          </Col>
        ))}
      </Row>

      <Row gutter={[16, 16]}>
        <Col xs={24} lg={14}>
          <Card className="panel-card" title="Phản ánh mới nhất">
            <Table
              rowKey="id"
              pagination={false}
              dataSource={summary?.recentReports ?? []}
              columns={[
                {
                  title: "Tiêu đề",
                  dataIndex: "title",
                  render: (_value, record) => (
                    <Link to={`/admin/phan-anh/${record.id}`}>{record.title}</Link>
                  ),
                },
                { title: "Trạng thái", dataIndex: "status", render: (value) => <Tag>{value}</Tag> },
                { title: "Khu vực", render: (_value, record) => `${record.wardName}, ${record.districtName}` },
              ]}
            />
          </Card>
        </Col>
        <Col xs={24} lg={10}>
          <Card className="panel-card" title="Phân bố danh mục">
            <List
              dataSource={summary?.categoryCounts ?? []}
              renderItem={(item) => (
                <List.Item>
                  <Typography.Text>{item.label}</Typography.Text>
                  <strong>{item.count}</strong>
                </List.Item>
              )}
            />
          </Card>
        </Col>
      </Row>
    </div>
  );
}
