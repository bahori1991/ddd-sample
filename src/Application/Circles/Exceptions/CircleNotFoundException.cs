using Api.Domain.Circles;

namespace Api.Application.Circles.Exceptions;

public class CircleNotFoundException(CircleId id)
    : Exception($"サークル '{id.Value}' が見つかりません")
{
    public CircleId Id { get; } = id;
}
