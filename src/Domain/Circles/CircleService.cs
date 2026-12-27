namespace Api.Domain.Circles;

public sealed class CircleService(ICircleRepository circleRepository)
{
    private readonly ICircleRepository _circleRepository = circleRepository;

    public async Task<bool> Exists(CircleName name)
    {
        var exisingCircle = await _circleRepository.FindByNameAsync(name);

        return exisingCircle is not null;
    }
}
