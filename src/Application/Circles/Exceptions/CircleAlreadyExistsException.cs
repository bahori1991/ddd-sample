using Api.Domain.Circles;

namespace Api.Application.Circles.Exceptions;

public class CircleAlreadyExistsException(CircleName name)
    : Exception($"サークル名 '{name.Value}' は既に存在します")
{
    public CircleName Name { get; } = name;
}
