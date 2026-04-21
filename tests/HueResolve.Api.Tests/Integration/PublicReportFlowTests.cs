using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HueResolve.Api.Contracts.Admin;
using HueResolve.Api.Contracts.Public;

namespace HueResolve.Api.Tests.Integration;

public sealed class PublicReportFlowTests(TestWebApplicationFactory factory) : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    [Fact]
    public async Task CreateTrackAndProcessReport_FullFlowWorks()
    {
        using var formData = new MultipartFormDataContent
        {
            { new StringContent("Đèn tín hiệu giao thông hỏng tại nút giao"), "title" },
            { new StringContent("Đèn đỏ không hoạt động từ sáng, giao thông lộn xộn."), "description" },
            { new StringContent("Nguyễn Văn A"), "reporterName" },
            { new StringContent("0912 345 678"), "reporterPhone" },
            { new StringContent("Ngã tư Hùng Vương"), "addressText" },
            { new StringContent("Vĩnh Ninh"), "wardName" },
            { new StringContent("Thành phố Huế"), "districtName" },
            { new StringContent("16.4637"), "latitude" },
            { new StringContent("107.5909"), "longitude" }
        };

        var createResponse = await _client.PostAsync("/api/public/reports", formData);
        var createBody = await createResponse.Content.ReadAsStringAsync();
        Assert.True(createResponse.IsSuccessStatusCode, createBody);

        var created = JsonSerializer.Deserialize<CreateReportResponse>(createBody, _jsonOptions);
        Assert.NotNull(created);
        Assert.StartsWith("HR-", created!.TrackingCode);

        var trackResponse = await _client.PostAsJsonAsync(
            "/api/public/reports/track",
            new TrackReportRequest
            {
                TrackingCode = created.TrackingCode,
                Phone = "0912345678"
            });

        var trackBody = await trackResponse.Content.ReadAsStringAsync();
        Assert.True(trackResponse.IsSuccessStatusCode, trackBody);
        var tracked = JsonSerializer.Deserialize<PublicReportDetailResponse>(trackBody, _jsonOptions);
        Assert.NotNull(tracked);
        Assert.Equal(created.TrackingCode, tracked!.TrackingCode);

        var loginResponse = await _client.PostAsJsonAsync(
            "/api/admin/auth/login",
            new AdminLoginRequest
            {
                Username = "admin",
                Password = "Admin@123"
            });

        loginResponse.EnsureSuccessStatusCode();
        var loginPayload = await loginResponse.Content.ReadFromJsonAsync<AdminLoginResponse>(_jsonOptions);
        Assert.NotNull(loginPayload);

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", loginPayload!.AccessToken);

        var reportsResponse = await _client.GetAsync("/api/admin/reports");
        reportsResponse.EnsureSuccessStatusCode();

        var reports = await reportsResponse.Content.ReadFromJsonAsync<List<AdminReportSummaryDto>>(_jsonOptions);
        Assert.NotNull(reports);
        var createdReport = Assert.Single(reports!, x => x.TrackingCode == created.TrackingCode);

        var updateStatusResponse = await _client.PatchAsJsonAsync(
            $"/api/admin/reports/{createdReport.Id}/status",
            new UpdateReportStatusRequest { Status = "DangXuLy", Note = "Đã chuyển đội kỹ thuật kiểm tra." });

        var updateStatusBody = await updateStatusResponse.Content.ReadAsStringAsync();
        Assert.True(updateStatusResponse.IsSuccessStatusCode, updateStatusBody);
        var updatedReport = JsonSerializer.Deserialize<AdminReportDetailDto>(updateStatusBody, _jsonOptions);
        Assert.NotNull(updatedReport);
        Assert.Equal("DangXuLy", updatedReport!.Status);
    }
}
