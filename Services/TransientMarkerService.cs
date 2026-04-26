namespace CampusRouteLab.Services;

public class TransientMarkerService : ITransientMarkerService
{
    public Guid MarkerId { get; } = Guid.NewGuid();
}