using LMS.Domain.Common;

namespace LMS.Domain.Entities
{
    public class InvoiceItem : BaseEntity<Guid>
    {
        public Guid InvoiceId { get; private set; }
        public virtual Invoice? Invoice { get; private set; }

        public string Description { get; private set; } = string.Empty;

        public decimal Quantity { get; private set; }

        public decimal UnitPrice { get; private set; }

        public decimal LineTotal { get; private set; }

        private InvoiceItem()
        {
        }

        public static InvoiceItem Create(
            Guid invoiceId,
            string description,
            decimal quantity,
            decimal unitPrice)
        {
            var normalizedQuantity = Math.Max(0m, quantity);
            var normalizedUnitPrice = Math.Max(0m, unitPrice);

            return new InvoiceItem
            {
                InvoiceId = invoiceId,
                Description = description.Trim(),
                Quantity = normalizedQuantity,
                UnitPrice = normalizedUnitPrice,
                LineTotal = Math.Round(normalizedQuantity * normalizedUnitPrice, 2, MidpointRounding.AwayFromZero)
            };
        }
    }
}
