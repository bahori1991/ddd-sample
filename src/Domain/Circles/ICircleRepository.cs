namespace Api.Domain.Circles;

public interface ICircleRepository
{
    Task SaveAsync(Circle circle, CancellationToken ct = default);
    Task<Circle?> FindByIdAsync(CircleId id, CancellationToken ct = default);
    Task<Circle?> FindByNameAsync(CircleName name, CancellationToken ct = default);
}
