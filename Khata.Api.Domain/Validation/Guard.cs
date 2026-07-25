namespace Khata.Api.Domain.Validation;

public static class Guard
{
    public static void AgainstNull(object value, string name)
    {
        if (value is null)
        {
            throw new ArgumentNullException(name);
        }
    }

    public static void AgainstEmpty(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{name} cannot be empty.", name);
        }
    }

    public static void AgainstEmpty(Guid value, string name)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException($"{name} cannot be empty.", name);
        }
    }
}
