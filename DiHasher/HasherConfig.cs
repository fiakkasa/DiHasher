using System.ComponentModel.DataAnnotations;

namespace DiHasher;

public record HasherConfig
{
    [StringLength(256, MinimumLength = 1)]
    [RegularExpression(@"^[\S]+$")]
    public string SecretKey { get; init; } = string.Empty;
}
