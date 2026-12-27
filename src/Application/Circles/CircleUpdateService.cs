using Api.Application.Circles.Command;
using Api.Application.Circles.Exceptions;
using Api.Domain.Circles;

namespace Api.Application.Circles;

public class CircleUpdateService(ICircleRepository circleRepository, CircleService circleService)
{
    private readonly ICircleRepository _circleRepository = circleRepository;
    private readonly CircleService _circleService = circleService;

    public async Task Handle(CircleUpdateCommand command)
    {
        var circleId = CircleId.Create(command.CircleId);
        var circle =
            await _circleRepository.FindByIdAsync(circleId)
            ?? throw new CircleNotFoundException(circleId);

        if (command.CircleName is not null)
        {
            var name = CircleName.Create(command.CircleName);
            circle.ChangeCircleName(name);

            if (await _circleService.Exists(name))
            {
                throw new CircleAlreadyExistsException(name);
            }

            await _circleRepository.SaveAsync(circle);
        }
    }
}
