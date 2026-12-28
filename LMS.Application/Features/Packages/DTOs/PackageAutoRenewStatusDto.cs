namespace LMS.Application.Features.Packages.DTOs
{
    public class PackageAutoRenewStatusDto
    {
        public Guid PackageId { get; set; }
        public bool AutoRenewEnabled { get; set; }
        public DateTime? NextRenewalAtUtc { get; set; }
        public decimal? NextRenewalAmountSnapshot { get; set; }
        public DateTime? AutoRenewCancelledAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
    }
}
