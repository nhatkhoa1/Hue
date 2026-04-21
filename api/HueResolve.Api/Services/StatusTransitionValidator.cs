using HueResolve.Api.Domain;

namespace HueResolve.Api.Services;

public sealed class StatusTransitionValidator
{
    public bool CanTransition(ReportStatus currentStatus, ReportStatus nextStatus)
    {
        if (currentStatus == nextStatus)
        {
            return false;
        }

        return currentStatus switch
        {
            ReportStatus.TiepNhan => nextStatus is ReportStatus.DangXuLy or ReportStatus.TuChoi,
            ReportStatus.DangXuLy => nextStatus is ReportStatus.HoanThanh or ReportStatus.TuChoi,
            ReportStatus.HoanThanh => false,
            ReportStatus.TuChoi => false,
            _ => false
        };
    }
}
