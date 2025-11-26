using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace DiHasher.Tests;

public class HasherServiceTests
{
    private readonly HasherService _hasherService;
    private readonly ILogger<HasherService> _logger = Substitute.For<ILogger<HasherService>>();
    private readonly IOptionsMonitor<HasherConfig> _optionsMonitor = Substitute.For<IOptionsMonitor<HasherConfig>>();

    public HasherServiceTests()
    {
        _hasherService = new HasherService(_optionsMonitor, _logger);
    }

    [Theory]
    [InlineData("test", "mysecretkey", "D152B5E7762B182562EA503C78488364116DB00478F276DDCF0344E27A7C0D88")]
    [InlineData("hello", "super_secret_key", "E6A95D667D389B71C147CDE41193CCC31034B681BA4B8340EA04D02609EB8E79")]
    public void Hasher_Should_Hash_String_Correctly(string input, string secretKey, string expectedHash)
    {
        _optionsMonitor.CurrentValue.Returns(new HasherConfig { SecretKey = secretKey });

        var result = _hasherService.Hash(input);

        Assert.True(result.IsT0);
        Assert.Equal(64, result.AsT0.Length);
        Assert.Equal(expectedHash, result.AsT0);
    }

    [Fact]
    public void Hasher_Should_Return_Exception_On_Error()
    {
        _optionsMonitor.CurrentValue.Throws(new ValidationException("Splash!"));

        var result = _hasherService.Hash("input");

        Assert.True(result.IsT1);
        _logger.Received(1).Log(
            LogLevel.Error,
            Arg.Any<EventId>(),
            Arg.Any<object>(),
            Arg.Is<ValidationException>(x => x.Message == "Splash!"),
            Arg.Any<Func<object, Exception?, string>>()
        );
    }
}
