using RequestAccountingSystem.Core;

namespace RequestAccountingSystem.Reporting
{
    public interface IReportService
    {
        int GetTotalRequests();
        int GetRequestsByStatus(RequestStatus status);
        string GenerateReport();
    }
}