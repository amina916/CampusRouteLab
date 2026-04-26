namespace CampusRouteLab.Services;

public class DiagnosticsReportService
{
    private readonly IAppInfoService _appInfo;
    private readonly IRequestContextService _requestContext;
    private readonly ITransientMarkerService _transient1;
    private readonly ITransientMarkerService _transient2;

    public DiagnosticsReportService(
        IAppInfoService appInfo,
        IRequestContextService requestContext,
        ITransientMarkerService transient1,
        ITransientMarkerService transient2)
    {
        _appInfo = appInfo;
        _requestContext = requestContext;
        _transient1 = transient1;
        _transient2 = transient2;
    }

    public object GetReport()
    {
        return new
        {
            singleton = new
            {
                appInstanceId = _appInfo.AppInstanceId,
                startedAt = _appInfo.StartedAt
            },
            scoped = new
            {
                requestId = _requestContext.RequestId,
                createdAt = _requestContext.CreatedAt
            },
            transient = new
            {
                firstMarker = _transient1.MarkerId,
                secondMarker = _transient2.MarkerId,
                areEqual = _transient1.MarkerId == _transient2.MarkerId
            }
        };
    }
}