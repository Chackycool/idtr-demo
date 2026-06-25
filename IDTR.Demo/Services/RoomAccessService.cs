using System.Security.Cryptography;
using System.Text;

namespace IDTR.Demo.Services;

public sealed class RoomAccessService(IConfiguration configuration)
{
    public bool IsConfigured => !string.IsNullOrWhiteSpace(ConfiguredCode);

    public bool IsValid(string suppliedCode)
    {
        var configuredCode = ConfiguredCode;
        if (string.IsNullOrWhiteSpace(configuredCode) || string.IsNullOrWhiteSpace(suppliedCode))
            return false;

        var expected = SHA256.HashData(Encoding.UTF8.GetBytes(configuredCode));
        var supplied = SHA256.HashData(Encoding.UTF8.GetBytes(suppliedCode));
        return CryptographicOperations.FixedTimeEquals(expected, supplied);
    }

    private string? ConfiguredCode => configuration["Collaboration:AccessCode"];
}
