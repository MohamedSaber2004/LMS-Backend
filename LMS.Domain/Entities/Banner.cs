using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class Banner : BaseEntity<Guid>
    {
        public string Title { get; private set; } = string.Empty;
        public string ImageName { get; private set; } = string.Empty;

        private bool _initialIsActive = true;

        private Banner()
        {
        }

        public static Banner Create(
            string title,
            string imageName,
            bool isActive = true)
        {
            var banner = new Banner
            {
                Title = title,
                ImageName = imageName,
                _initialIsActive = isActive
            };

            if (!isActive)
            {
                banner.SetActiveState(false, "System");
            }

            return banner;
        }

        public override void MarkAsCreated(string createdBy, DateTime? createdAt = null)
        {
            var wasActive = _initialIsActive;
            base.MarkAsCreated(createdBy, createdAt);
            if (!wasActive)
            {
                SetActiveState(false, createdBy);
            }
        }

        public void Update(
            string title,
            string imageName,
            bool isActive,
            string? updatedBy = null)
        {
            Title = title;
            ImageName = imageName;
            _initialIsActive = isActive;
            SetActiveState(isActive, updatedBy ?? "System");
        }

        public void ToggleStatus(string? updatedBy = null)
        {
            var newStatus = !IsActive;
            _initialIsActive = newStatus;
            SetActiveState(newStatus, updatedBy ?? "System");
        }
    }
}
