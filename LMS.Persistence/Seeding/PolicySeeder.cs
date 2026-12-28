using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Persistence.Seeding
{
    public static class PolicySeeder
    {
        public static async Task<int> SeedAsync(
            LmsDbContext context,
            CancellationToken cancellationToken = default)
        {
            var existingKeys = await context.Policies
                .IgnoreQueryFilters()
                .Select(policy => new { policy.Type, policy.Audience })
                .ToListAsync(cancellationToken);

            var existingSet = existingKeys
                .Select(k => (k.Type, k.Audience))
                .ToHashSet();

            var rows = 0;

            foreach (var seed in LearnerSeeds)
            {
                if (existingSet.Contains((seed.Type, PolicyAudience.Learner)))
                {
                    continue;
                }

                var policy = Policy.Create(seed.Type, PolicyAudience.Learner, seed.Title, seed.Sections.Select(section =>
                    new PolicySection(section.Title, section.Body)));

                await context.Policies.AddAsync(policy, cancellationToken);
                rows += await context.SaveChangesAsync(cancellationToken);
            }

            foreach (var seed in InstructorSeeds)
            {
                if (existingSet.Contains((seed.Type, PolicyAudience.Instructor)))
                {
                    continue;
                }

                var policy = Policy.Create(seed.Type, PolicyAudience.Instructor, seed.Title, seed.Sections.Select(section =>
                    new PolicySection(section.Title, section.Body)));

                await context.Policies.AddAsync(policy, cancellationToken);
                rows += await context.SaveChangesAsync(cancellationToken);
            }

            var hasGeneralPolicy = await context.GeneralPolicies
                .IgnoreQueryFilters()
                .AnyAsync(cancellationToken);

            if (!hasGeneralPolicy)
            {
                var generalPolicy = GeneralPolicy.Create(
                    GeneralPolicySeed.Title,
                    GeneralPolicySeed.Sections.Select(section => new PolicySection(section.Title, section.Body)));

                await context.GeneralPolicies.AddAsync(generalPolicy, cancellationToken);
                rows += await context.SaveChangesAsync(cancellationToken);
            }

            return rows;
        }

        private static readonly (PolicyType Type, string Title, (string Title, string Body)[] Sections)[] LearnerSeeds =
        {
            (PolicyType.Terms, "Terms & conditions", new[]
            {
                ("Using SOPHIA",
                    "SOPHIA pairs learners with vetted Arabic teachers for live 1-to-1 and group lessons. "
                    + "You are responsible for keeping your account details secure and for attending scheduled lessons on time."),
                ("Bookings & scheduling",
                    "Lessons can be booked from the time slots each teacher publishes. A booking is confirmed only after "
                    + "successful payment, and the held slot is released if payment fails."),
                ("Cancellations & refunds",
                    "You can cancel or reschedule a lesson at least 12 hours before it starts. Inside 12 hours, cancel and "
                    + "reschedule are locked. Eligible refunds are credited to your SOPHIA wallet, once only."),
                ("Account & subscription",
                    "Keep your subscription active to access paid lessons and courses. We may suspend accounts that abuse "
                    + "teachers or other students.")
            }),
            (PolicyType.Privacy, "Privacy policy", new[]
            {
                ("Information we collect",
                    "We collect the details you provide when you sign up, such as your name, email address, and profile "
                    + "information, together with the activity you generate on SOPHIA: bookings, attendance, messages, and payments."),
                ("How we use your information",
                    "Your information is used to run your account, schedule lessons, connect you with teachers, process "
                    + "payments, and improve the platform. We do not sell your personal data."),
                ("Sharing with teachers",
                    "Teachers can see the profile details and lesson activity needed to teach you. We share data with service "
                    + "providers such as payment and hosting partners only as far as needed to operate SOPHIA."),
                ("Keeping your data safe",
                    "Access to personal data is limited to authorised staff, protected in transit and at rest, and retained "
                    + "only for as long as your account is active or as required by law."),
                ("Your choices",
                    "You can review and update your profile at any time, and you can ask us to export or delete your personal "
                    + "data. Some records may be kept where the law requires it.")
            }),
            (PolicyType.Refund, "Refund policy", new[]
            {
                ("When a refund applies",
                    "Sessions you cancel or reschedule at least 12 hours before the start time are eligible for a refund. "
                    + "Inside the 12-hour window the booking is locked and no refund is issued."),
                ("How refunds are issued",
                    "Approved refunds are returned to your SOPHIA wallet credit, not to your card or bank account. Wallet "
                    + "credit is applied to your next bookings and is issued once per cancelled session."),
                ("Late cancellations and no-shows",
                    "Cancellations made inside the notice window and learners who do not attend a confirmed session are not "
                    + "refunded, because the teacher's time has already been reserved."),
                ("Teacher cancellations and platform issues",
                    "If a teacher cancels a session, or the session cannot be delivered because of a problem on SOPHIA, the "
                    + "full amount is returned to your wallet without you having to request it.")
            })
        };

        private static readonly (PolicyType Type, string Title, (string Title, string Body)[] Sections)[] InstructorSeeds =
        {
            (PolicyType.Terms, "Instructor terms & conditions", new[]
            {
                ("Teaching on SOPHIA",
                    "Approved instructors can publish availability and teach live 1-to-1 and group Arabic lessons on SOPHIA. "
                    + "You are responsible for keeping your profile accurate and delivering scheduled lessons on time."),
                ("Availability & scheduling",
                    "You must keep your calendar up to date. Confirmed bookings should be honored, and any necessary "
                    + "changes should be made outside the 12-hour notice window."),
                ("Cancellations & conduct",
                    "Repeated late cancellations, no-shows, or unprofessional conduct may lead to account restrictions or "
                    + "suspension in accordance with SOPHIA's instructor ban policy."),
                ("Payouts & compliance",
                    "Earnings are calculated per completed lesson according to your agreed rate and platform terms. "
                    + "You agree not to solicit learners off-platform.")
            }),
            (PolicyType.Privacy, "Instructor privacy policy", new[]
            {
                ("Information we collect",
                    "We collect your profile details, qualifications, verification documents, teaching availability, "
                    + "lesson history, messages, and payout information."),
                ("How we use your information",
                    "Your information is used to verify your account, display your teaching profile to learners, manage "
                    + "bookings, process payouts, and maintain platform quality. We do not sell your personal data."),
                ("Sharing with learners",
                    "Learners can view your public instructor profile, ratings, and available time slots. We share data "
                    + "with payment and hosting partners only as needed to operate SOPHIA."),
                ("Keeping your data safe",
                    "Access to personal and payout data is limited to authorised staff, protected in transit and at rest, "
                    + "and retained only as long as required to operate your account or comply with the law.")
            }),
            (PolicyType.Refund, "Instructor refund & cancellation policy", new[]
            {
                ("Instructor-initiated cancellations",
                    "If you cancel a confirmed session, the learner receives a full refund to their SOPHIA wallet and the "
                    + "session is not payable to you."),
                ("Learner cancellations",
                    "If a learner cancels at least 12 hours before the start time, the slot is released and no payout is "
                    + "issued. Late cancellations and no-shows are handled according to platform policy."),
                ("Platform or technical issues",
                    "If a session cannot be delivered due to a verified platform outage, learners are refunded in full "
                    + "and instructors are not penalized.")
            })
        };

        private static readonly (string Title, (string Title, string Body)[] Sections) GeneralPolicySeed =
        (
            "General platform policy",
            new[]
            {
                ("Acceptable use",
                    "All users of SOPHIA must treat others with respect and comply with applicable laws. Harassment, "
                    + "fraud, and unauthorized sharing of course materials are strictly prohibited."),
                ("Platform availability",
                    "We strive to keep SOPHIA available and reliable, though scheduled maintenance or unexpected outages "
                    + "may occasionally interrupt service."),
                ("Policy updates",
                    "We may update these general policies from time to time. Continued use of the platform after updates "
                    + "are published constitutes acceptance of the revised policy.")
            }
        );
    }
}
