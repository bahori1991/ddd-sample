namespace Api.Domain.Users
{
    public readonly record struct UserName
    {
        public string Value { get; }

        private UserName(string value)
        {
            if (value.Trim().Length < 3)
            {
                throw new ArgumentException("ユーザー名は3文字以上にしてください", nameof(value));
            }

            Value = value.Trim();
        }

        public static UserName Create(string name)
        {
            return new UserName(name);
        }
    }
}
