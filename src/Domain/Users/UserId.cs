namespace Api.Domain.Users
{
    public readonly record struct UserId
    {
        public long Value { get; }

        private UserId(long value)
        {
            Value = value;
        }

        public static UserId Create(long id)
        {
            return new UserId(id);
        }
    }
}
