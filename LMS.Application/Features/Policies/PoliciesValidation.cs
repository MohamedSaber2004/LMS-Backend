using LMS.Application.Localization;
using LMS.Domain.Enums;

namespace LMS.Application.Features.Policies
{
    internal static class PoliciesValidation
    {
        public static string DisplayNameKey(PolicyType type) => type switch
        {
            PolicyType.Privacy => LocalizationKeys.Policies.PrivacyName,
            PolicyType.Refund => LocalizationKeys.Policies.RefundName,
            _ => LocalizationKeys.Policies.TermsName
        };
    }
}
