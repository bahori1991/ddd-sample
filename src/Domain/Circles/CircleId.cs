namespace Api.Domain.Circles;

public readonly record struct CircleId
{
    public long Value { get; }

    private CircleId(long value)
    {
        Value = value;
    }

    public static CircleId Create(long id)
    {
        return new CircleId(id);
    }
}
