namespace Api.Domain.Circles;

public sealed record CircleName
{
    public string Value { get; }

    private CircleName(string value)
    {
        ArgumentException.ThrowIfNullOrEmpty(value);

        string trimmed = value.Trim();

        if (trimmed.Length < 3 || trimmed.Length > 20)
        {
            throw new ArgumentException(
                $"サークル名は3文字以上20文字以下にしてください。対象の文字列: {trimmed} 文字数: {trimmed.Length}"
            );
        }

        Value = trimmed;
    }

    public static CircleName Create(string name)
    {
        return new CircleName(name);
    }
}
