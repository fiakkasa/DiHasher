using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using OneOf;

namespace DiHasher;

public class HasherService(
    IOptionsMonitor<HasherConfig> options,
    ILogger<HasherService> logger
) : IHasherService
{
    public OneOf<string, Exception> Hash(string input)
    {
        try
        {
            var config = options.CurrentValue;

            var secretKeyBytes = Encoding.UTF8.GetBytes(config.SecretKey);
            using var hashEngine = new HMACSHA256(secretKeyBytes);
            var inputBytes = Encoding.UTF8.GetBytes(input);
            var hash = hashEngine.ComputeHash(inputBytes);

            return Convert.ToHexString(hash);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get compute hash for input: {Input}", input);

            return ex;
        }
    }
}
