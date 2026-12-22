using LMS.Application.Common.Interfaces;
using LMS.Application.Features.Invoices.DTOs;
using LMS.Domain.Enums;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace LMS.Infrastructure.Services.Invoices
{
    public sealed class InvoicePdfService : IInvoicePdfService
    {
        private static readonly string PrimaryColor = "#1E3A8A";
        private static readonly string AccentColor = "#2563EB";
        private static readonly string MutedTextColor = "#64748B";
        private static readonly string BodyTextColor = "#0F172A";
        private static readonly string BorderColor = "#E2E8F0";
        private static readonly string SurfaceColor = "#F8FAFC";

        static InvoicePdfService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public byte[] GenerateInvoicePdf(InvoiceDto invoice)
        {
            ArgumentNullException.ThrowIfNull(invoice);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(style => style.FontSize(10).FontColor(BodyTextColor));

                    page.Header().Element(header => ComposeHeader(header, invoice));
                    page.Content().Element(content => ComposeContent(content, invoice));
                    page.Footer().Element(ComposeFooter);
                });
            });

            return document.GeneratePdf();
        }

        private static void ComposeHeader(IContainer container, InvoiceDto invoice)
        {
            var (badgeBg, badgeText) = GetStatusColors(invoice.Status);

            container.PaddingBottom(20).Column(column =>
            {
                column.Item().Row(row =>
                {
                    row.RelativeItem().Column(left =>
                    {
                        left.Item().Text("LMS Invoice")
                            .FontSize(22)
                            .SemiBold()
                            .FontColor(PrimaryColor);

                        left.Item().PaddingTop(4).Text($"#{invoice.InvoiceNumber}")
                            .FontSize(12)
                            .SemiBold()
                            .FontColor(MutedTextColor);
                    });

                    row.ConstantItem(180).AlignRight().Column(right =>
                    {
                        right.Item().AlignRight().Background(badgeBg).PaddingVertical(4).PaddingHorizontal(10)
                            .Text(invoice.Status.ToString().ToUpperInvariant())
                            .FontSize(9)
                            .Bold()
                            .FontColor(badgeText);

                        right.Item().PaddingTop(8).AlignRight().Text(text =>
                        {
                            text.Span("Issued: ").FontColor(MutedTextColor).FontSize(9);
                            text.Span(FormatDate(invoice.IssuedAtUtc)).SemiBold().FontSize(9);
                        });

                        if (invoice.DueDateUtc.HasValue)
                        {
                            right.Item().PaddingTop(2).AlignRight().Text(text =>
                            {
                                text.Span("Due: ").FontColor(MutedTextColor).FontSize(9);
                                text.Span(FormatDate(invoice.DueDateUtc.Value)).SemiBold().FontSize(9);
                            });
                        }

                        if (invoice.PaidAtUtc.HasValue)
                        {
                            right.Item().PaddingTop(2).AlignRight().Text(text =>
                            {
                                text.Span("Paid: ").FontColor(MutedTextColor).FontSize(9);
                                text.Span(FormatDate(invoice.PaidAtUtc.Value)).SemiBold().FontSize(9);
                            });
                        }
                    });
                });

                column.Item().PaddingTop(14).LineHorizontal(1).LineColor(BorderColor);
            });
        }

        private static void ComposeContent(IContainer container, InvoiceDto invoice)
        {
            container.PaddingVertical(10).Column(column =>
            {
                column.Spacing(20);

                column.Item().Element(c => ComposeBillTo(c, invoice));
                column.Item().Element(c => ComposeItemsTable(c, invoice));
                column.Item().Element(c => ComposeTotals(c, invoice));

                if (!string.IsNullOrWhiteSpace(invoice.Notes))
                {
                    column.Item().Element(c => ComposeNotes(c, invoice.Notes!));
                }
            });
        }

        private static void ComposeBillTo(IContainer container, InvoiceDto invoice)
        {
            container.Background(SurfaceColor)
                .Border(1)
                .BorderColor(BorderColor)
                .Padding(14)
                .Column(column =>
                {
                    column.Item().Text("BILL TO")
                        .FontSize(8)
                        .Bold()
                        .FontColor(MutedTextColor);

                    column.Item().PaddingTop(4).Text(string.IsNullOrWhiteSpace(invoice.LearnerFullName) ? "Learner" : invoice.LearnerFullName)
                        .FontSize(12)
                        .SemiBold()
                        .FontColor(BodyTextColor);

                    if (!string.IsNullOrWhiteSpace(invoice.LearnerEmail))
                    {
                        column.Item().PaddingTop(2).Text(invoice.LearnerEmail)
                            .FontSize(9.5f)
                            .FontColor(MutedTextColor);
                    }
                });
        }

        private static void ComposeItemsTable(IContainer container, InvoiceDto invoice)
        {
            var items = invoice.Items ?? new List<InvoiceItemDto>();

            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(30);
                    columns.RelativeColumn(4);
                    columns.RelativeColumn(1);
                    columns.RelativeColumn(1.5f);
                    columns.RelativeColumn(1.5f);
                });

                table.Header(header =>
                {
                    header.Cell().Element(HeaderCellStyle).Text("#");
                    header.Cell().Element(HeaderCellStyle).Text("Description");
                    header.Cell().Element(HeaderCellStyle).AlignRight().Text("Qty");
                    header.Cell().Element(HeaderCellStyle).AlignRight().Text("Unit Price");
                    header.Cell().Element(HeaderCellStyle).AlignRight().Text("Total");

                    static IContainer HeaderCellStyle(IContainer cell)
                        => cell.Background(PrimaryColor)
                            .PaddingVertical(8)
                            .PaddingHorizontal(8)
                            .DefaultTextStyle(x => x.FontSize(9).SemiBold().FontColor(Colors.White));
                });

                if (items.Count == 0)
                {
                    table.Cell().ColumnSpan(5)
                        .BorderBottom(1)
                        .BorderColor(BorderColor)
                        .PaddingVertical(14)
                        .PaddingHorizontal(8)
                        .AlignCenter()
                        .Text("No line items.")
                        .Italic()
                        .FontColor(MutedTextColor);
                }
                else
                {
                    for (var i = 0; i < items.Count; i++)
                    {
                        var item = items[i];
                        var rowBg = i % 2 == 1 ? SurfaceColor : "#FFFFFF";

                        table.Cell().Element(c => RowCellStyle(c, rowBg)).Text((i + 1).ToString());
                        table.Cell().Element(c => RowCellStyle(c, rowBg)).Text(item.Description);
                        table.Cell().Element(c => RowCellStyle(c, rowBg)).AlignRight().Text($"{item.Quantity:0.##}");
                        table.Cell().Element(c => RowCellStyle(c, rowBg)).AlignRight().Text(FormatMoney(item.UnitPrice, invoice.Currency));
                        table.Cell().Element(c => RowCellStyle(c, rowBg)).AlignRight().Text(FormatMoney(item.LineTotal, invoice.Currency)).SemiBold();
                    }
                }

                static IContainer RowCellStyle(IContainer cell, string background)
                    => cell.Background(background)
                        .BorderBottom(1)
                        .BorderColor(BorderColor)
                        .PaddingVertical(8)
                        .PaddingHorizontal(8)
                        .DefaultTextStyle(x => x.FontSize(9.5f).FontColor(BodyTextColor));
            });
        }

        private static void ComposeTotals(IContainer container, InvoiceDto invoice)
        {
            container.AlignRight().Width(240).Column(column =>
            {
                column.Spacing(6);

                column.Item().Row(row =>
                {
                    row.RelativeItem().Text("SubTotal").FontColor(MutedTextColor);
                    row.ConstantItem(120).AlignRight().Text(FormatMoney(invoice.SubTotal, invoice.Currency));
                });

                column.Item().Row(row =>
                {
                    row.RelativeItem().Text("Discount").FontColor(MutedTextColor);
                    row.ConstantItem(120).AlignRight().Text($"- {FormatMoney(invoice.DiscountAmount, invoice.Currency)}");
                });

                column.Item().Row(row =>
                {
                    row.RelativeItem().Text("Tax").FontColor(MutedTextColor);
                    row.ConstantItem(120).AlignRight().Text(FormatMoney(invoice.TaxAmount, invoice.Currency));
                });

                column.Item().PaddingTop(4).Background(SurfaceColor)
                    .Border(1)
                    .BorderColor(AccentColor)
                    .PaddingVertical(8)
                    .PaddingHorizontal(10)
                    .Row(row =>
                    {
                        row.RelativeItem().Text("Total").FontSize(11).Bold().FontColor(PrimaryColor);
                        row.ConstantItem(120).AlignRight().Text(FormatMoney(invoice.TotalAmount, invoice.Currency))
                            .FontSize(11)
                            .Bold()
                            .FontColor(PrimaryColor);
                    });
            });
        }

        private static void ComposeNotes(IContainer container, string notes)
        {
            container.PaddingTop(8)
                .BorderLeft(3)
                .BorderColor(AccentColor)
                .PaddingLeft(12)
                .PaddingVertical(4)
                .Column(column =>
                {
                    column.Item().Text("NOTES")
                        .FontSize(8)
                        .Bold()
                        .FontColor(MutedTextColor);

                    column.Item().PaddingTop(4).Text(notes)
                        .FontSize(9.5f)
                        .FontColor(BodyTextColor);
                });
        }

        private static void ComposeFooter(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().LineHorizontal(1).LineColor(BorderColor);
                column.Item().PaddingTop(8).Row(row =>
                {
                    row.RelativeItem().Text("Thank you for learning with us.")
                        .FontSize(8.5f)
                        .FontColor(MutedTextColor);

                    row.ConstantItem(120).AlignRight().Text(text =>
                    {
                        text.Span("Page ").FontSize(8.5f).FontColor(MutedTextColor);
                        text.CurrentPageNumber().FontSize(8.5f).SemiBold().FontColor(BodyTextColor);
                        text.Span(" of ").FontSize(8.5f).FontColor(MutedTextColor);
                        text.TotalPages().FontSize(8.5f).SemiBold().FontColor(BodyTextColor);
                    });
                });
            });
        }

        private static string FormatDate(DateTime utcDate)
            => utcDate.ToString("yyyy-MM-dd");

        private static string FormatMoney(decimal amount, string currency)
        {
            var code = string.IsNullOrWhiteSpace(currency) ? "EGP" : currency.Trim().ToUpperInvariant();
            return $"{amount:N2} {code}";
        }

        private static (string Background, string Text) GetStatusColors(InvoiceStatus status)
            => status switch
            {
                InvoiceStatus.Paid => ("#DCFCE7", "#166534"),
                InvoiceStatus.Pending => ("#FEF3C7", "#92400E"),
                InvoiceStatus.Cancelled => ("#FEE2E2", "#991B1B"),
                InvoiceStatus.Refunded => ("#E0E7FF", "#3730A3"),
                _ => ("#F1F5F9", "#334155")
            };
    }
}
