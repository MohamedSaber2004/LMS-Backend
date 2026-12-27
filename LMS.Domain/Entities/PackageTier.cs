using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class PackageTier : BaseEntity<Guid>
    {
        public string Name { get; private set; } = null!;
        public decimal TotalHours { get; private set; }
        public int TotalFullSessions => (int)Math.Floor(TotalHours / 1.0m);
        public int TotalHalfSessions => (int)Math.Floor(TotalHours / 0.5m);
        public SessionType Type { get; private set; }
        public decimal PricePerHour { get; private set; }
        public decimal TotalPrice { get; private set; }
        public string Description { get; private set; } = null!;

        public virtual ICollection<PackageTierInstructor> TierInstructors { get; private set; } = new List<PackageTierInstructor>();

        public static PackageTier Create(
            string name,
            decimal totalHours,
            string description,
            SessionType type,
            decimal pricePerHour = 0m,
            decimal? totalPrice = null)
        {
            return new PackageTier
            {
                Name = name,
                TotalHours = totalHours,
                Type = type,
                Description = description,
                PricePerHour = pricePerHour,
                TotalPrice = totalPrice ?? totalHours * pricePerHour
            };
        }

        public void Update(
            string name,
            decimal totalHours,
            string description,
            SessionType type,
            decimal pricePerHour = 0m,
            decimal? totalPrice = null)
        {
            Name = name;
            TotalHours = totalHours;
            Type = type;
            Description = description;
            PricePerHour = pricePerHour;
            TotalPrice = totalPrice ?? totalHours * pricePerHour;
        }
    }
}
