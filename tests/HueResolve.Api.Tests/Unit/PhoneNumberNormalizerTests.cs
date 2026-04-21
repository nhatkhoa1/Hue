using HueResolve.Api.Services;

namespace HueResolve.Api.Tests.Unit;

public sealed class PhoneNumberNormalizerTests
{
    [Theory]
    [InlineData("0912 345 678", "0912345678")]
    [InlineData("(0234)-123-456", "0234123456")]
    [InlineData("+84 912 000 999", "84912000999")]
    public void Normalize_StripsNonDigitCharacters(string input, string expected)
    {
        var actual = PhoneNumberNormalizer.Normalize(input);

        Assert.Equal(expected, actual);
    }
}
