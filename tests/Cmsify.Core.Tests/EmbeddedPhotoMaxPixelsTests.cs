using Cmsify.Core.EmbeddedMedia;
using Shouldly;

namespace Cmsify.Core.Tests;

public sealed class EmbeddedPhotoMaxPixelsTests
{
    private const long FortyEightMegapixels = 48_000_000;

    [Fact]
    public void A_host_limit_replaces_the_default_for_non_png_policies()
    {
        EmbeddedPhotoPolicy.ValidateDimensions(7200, 5760, "custom-webp-v1").ShouldBeFalse();
        EmbeddedPhotoPolicy.ValidateDimensions(7200, 5760, "custom-webp-v1", FortyEightMegapixels).ShouldBeTrue();
        EmbeddedPhotoPolicy.ValidateDimensions(7200, 6667, "custom-webp-v1", FortyEightMegapixels).ShouldBeFalse();
    }

    [Fact]
    public void The_edge_limit_still_applies_with_a_host_limit()
    {
        EmbeddedPhotoPolicy.ValidateDimensions(8193, 1, "custom-webp-v1", FortyEightMegapixels).ShouldBeFalse();
    }

    [Fact]
    public void The_png_limit_is_not_changed_by_the_host_limit()
    {
        EmbeddedPhotoPolicy.ValidateDimensions(6063, 4639, EmbeddedPhotoPolicy.PngNormalizationPolicyId, FortyEightMegapixels).ShouldBeTrue();
        EmbeddedPhotoPolicy.ValidateDimensions(6000, 5001, EmbeddedPhotoPolicy.PngNormalizationPolicyId, FortyEightMegapixels).ShouldBeFalse();
    }

    [Fact]
    public void Metadata_validation_uses_the_host_limit()
    {
        var source = new EmbeddedPhotoSourceMetadata("JPEG", 7200, 5760, 8, "sRGB", false, false);
        EmbeddedPhotoPolicy.ValidMetadata(source, "custom-webp-v1").ShouldBeFalse();
        EmbeddedPhotoPolicy.ValidMetadata(source, "custom-webp-v1", FortyEightMegapixels).ShouldBeTrue();
    }

    [Theory]
    [InlineData(0L, false)]
    [InlineData(-1L, false)]
    [InlineData(24_000_000L, true)]
    [InlineData(EmbeddedPhotoPolicy.MaximumSupportedPixels, true)]
    [InlineData(EmbeddedPhotoPolicy.MaximumSupportedPixels + 1, false)]
    public void The_host_limit_is_bounded(long value, bool valid) => EmbeddedPhotoPolicy.ValidPixelLimit(value).ShouldBe(valid);
}
