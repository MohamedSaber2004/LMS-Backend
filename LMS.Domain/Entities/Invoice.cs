using LMS.Domain.Common;
using LMS.Domain.Enums;

namespace LMS.Domain.Entities
{
    public class Invoice : BaseEntity<Guid>
    {
        public string InvoiceNumber { get; private set; } = string.Empty;

        public Guid LearnerId { get; private set; }
        public virtual Learner? Learner { get; private set; }

        public string Currency { get; private set; } = "EGP";

        public decimal SubTotal { get; private set; }

        public decimal DiscountAmount { get; private set; }

        public decimal TaxAmount { get; private set; }

        public decimal TotalAmount { get; private set; }

        public InvoiceStatus Status { get; private set; }

        public DateTime IssuedAtUtc { get; private set; }

        public DateTime? DueDateUtc { get; private set; }

        public DateTime? PaidAtUtc { get; private set; }

        public string? Notes { get; private set; }

        public virtual ICollection<InvoiceItem> Items { get; private set; } = new List<InvoiceItem>();

        private Invoice()
        {
        }

        public static Invoice Create(
            string invoiceNumber,
            Guid learnerId,
            string currency = "EGP",
            decimal discountAmount = 0m,
            decimal taxAmount = 0m,
            InvoiceStatus status = InvoiceStatus.Draft,
            DateTime? issuedAtUtc = null,
            DateTime? dueDateUtc = null,
            DateTime? paidAtUtc = null,
            string? notes = null,
            IEnumerable<InvoiceItem>? items = null)
        {
            var invoice = new Invoice
            {
                InvoiceNumber = invoiceNumber.Trim(),
                LearnerId = learnerId,
                Currency = string.IsNullOrWhiteSpace(currency) ? "EGP" : currency.Trim().ToUpperInvariant(),
                DiscountAmount = Math.Max(0m, discountAmount),
                TaxAmount = Math.Max(0m, taxAmount),
                Status = status,
                IssuedAtUtc = issuedAtUtc ?? AppNow,
                DueDateUtc = dueDateUtc,
                PaidAtUtc = paidAtUtc,
                Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
            };

            if (invoice.Status == InvoiceStatus.Paid && !invoice.PaidAtUtc.HasValue)
            {
                invoice.PaidAtUtc = AppNow;
            }

            if (items != null)
            {
                foreach (var item in items)
                {
                    invoice.Items.Add(item);
                }
            }

            invoice.RecalculateTotals();
            return invoice;
        }

        public void Update(
            Guid learnerId,
            string currency,
            decimal discountAmount,
            decimal taxAmount,
            InvoiceStatus status,
            DateTime? issuedAtUtc,
            DateTime? dueDateUtc,
            DateTime? paidAtUtc,
            string? notes)
        {
            LearnerId = learnerId;
            Currency = string.IsNullOrWhiteSpace(currency) ? "EGP" : currency.Trim().ToUpperInvariant();
            DiscountAmount = Math.Max(0m, discountAmount);
            TaxAmount = Math.Max(0m, taxAmount);
            Status = status;

            if (issuedAtUtc.HasValue)
            {
                IssuedAtUtc = issuedAtUtc.Value;
            }

            DueDateUtc = dueDateUtc;

            if (paidAtUtc.HasValue)
            {
                PaidAtUtc = paidAtUtc.Value;
            }
            else if (Status == InvoiceStatus.Paid && !PaidAtUtc.HasValue)
            {
                PaidAtUtc = AppNow;
            }

            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
            RecalculateTotals();
        }

        public void ReplaceItems(IEnumerable<InvoiceItem> items)
        {
            Items.Clear();
            foreach (var item in items)
            {
                Items.Add(item);
            }

            RecalculateTotals();
        }

        public void RecalculateTotals()
        {
            SubTotal = Items.Sum(i => i.LineTotal);
            TotalAmount = Math.Max(0m, SubTotal - DiscountAmount + TaxAmount);
        }
    }
}
