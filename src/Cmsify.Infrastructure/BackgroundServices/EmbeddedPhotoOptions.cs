using Cmsify.Core.EmbeddedMedia;

namespace Cmsify.Infrastructure.BackgroundServices;

public sealed class EmbeddedPhotoOptions : IEmbeddedPhotoUploadLimits
{
    public long MaximumOriginalBytes { get; set; } = EmbeddedPhotoPolicy.MaxBytes;
    public static readonly TimeSpan MaxUploadLease = TimeSpan.FromMinutes(10);
    public static readonly TimeSpan MaxProcessingLease = TimeSpan.FromMinutes(2);
    public bool Enabled { get; set; }
    public bool UploadOnlyEnabled { get; set; }
    public bool ProcessingEnabled { get; set; }
    public bool PngNormalizationEnabled { get; set; }
    public bool PngCicpSdrEnabled { get; set; }
    public bool JpegSdrBaseEnabled { get; set; }
    internal bool AllowsPolicy(string policyId) =>
        policyId == EmbeddedPhotoPolicy.PngNormalizationPolicyId ? PngNormalizationEnabled
            : policyId == EmbeddedPhotoPolicy.PngCicpSdrPolicyId ? PngCicpSdrEnabled
            : policyId == EmbeddedPhotoPolicy.JpegSdrBasePolicyId ? JpegSdrBaseEnabled : policyId == PolicyId;
    public string PolicyId { get; set; } = "phone-sdr-webp-v1";
    /// <summary>Largest source picture, in pixels, accepted by non-PNG policies. Defaults to 24 megapixels; bounded by <see cref="EmbeddedPhotoPolicy.MaximumSupportedPixels"/>. The 8192 pixel edge limit still applies.</summary>
    public long MaximumPixels { get; set; } = EmbeddedPhotoPolicy.MaxPixels;
    public TimeSpan UploadLeaseDuration { get; set; } = TimeSpan.FromMinutes(2);
    public TimeSpan UploadDeadline { get; set; } = TimeSpan.FromSeconds(90);
    public TimeSpan ProcessingLeaseDuration { get; set; } = TimeSpan.FromSeconds(45);
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(5);
}
