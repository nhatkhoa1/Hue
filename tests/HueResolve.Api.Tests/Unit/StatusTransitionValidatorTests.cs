using HueResolve.Api.Domain;
using HueResolve.Api.Services;

namespace HueResolve.Api.Tests.Unit;

public sealed class StatusTransitionValidatorTests
{
    private readonly StatusTransitionValidator _validator = new();

    [Theory]
    [InlineData(ReportStatus.TiepNhan, ReportStatus.DangXuLy, true)]
    [InlineData(ReportStatus.TiepNhan, ReportStatus.HoanThanh, false)]
    [InlineData(ReportStatus.DangXuLy, ReportStatus.HoanThanh, true)]
    [InlineData(ReportStatus.HoanThanh, ReportStatus.DangXuLy, false)]
    public void CanTransition_ReturnsExpectedValue(
        ReportStatus currentStatus,
        ReportStatus nextStatus,
        bool expected)
    {
        var actual = _validator.CanTransition(currentStatus, nextStatus);

        Assert.Equal(expected, actual);
    }
}
