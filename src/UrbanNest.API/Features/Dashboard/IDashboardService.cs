namespace UrbanNest.API.Features.Dashboard;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(
        int? restrictToUserId = null,
        CancellationToken cancellationToken = default);
}
