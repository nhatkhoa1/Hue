namespace HueResolve.Api.Services;

public static class PhoneNumberNormalizer
{
    public static string Normalize(string phoneNumber)
    {
        var digits = phoneNumber.Where(char.IsDigit).ToArray();
        return new string(digits);
    }
}
