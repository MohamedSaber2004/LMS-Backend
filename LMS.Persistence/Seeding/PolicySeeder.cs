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
            var existingTypes = await context.Policies
                .IgnoreQueryFilters()
                .Select(policy => policy.Type)
                .ToListAsync(cancellationToken);

            var rows = 0;

            foreach (var seed in Seeds)
            {
                if (existingTypes.Contains(seed.Type))
                {
                    continue;
                }

                var policy = Policy.Create(seed.Type, PolicyAudience.Learner, seed.Title, seed.Sections.Select(section =>
                    new PolicySection(section.Title, section.Body)));

                await context.Policies.AddAsync(policy, cancellationToken);
                rows += await context.SaveChangesAsync(cancellationToken);
            }

            return rows;
        }

        private static readonly (PolicyType Type, string Title, (string Title, string Body)[] Sections)[] Seeds =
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
    }
}
