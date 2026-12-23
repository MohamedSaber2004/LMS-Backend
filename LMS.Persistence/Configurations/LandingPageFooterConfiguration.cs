using System.Text.Json;
using LMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Configurations
{
    public class LandingPageFooterConfiguration : IEntityTypeConfiguration<LandingPageFooter>
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public void Configure(EntityTypeBuilder<LandingPageFooter> builder)
        {
            var comparer = new ValueComparer<List<FooterHyperLink>>(
                (a, b) => JsonSerializer.Serialize(a, JsonOptions) == JsonSerializer.Serialize(b, JsonOptions),
                v => v == null ? 0 : JsonSerializer.Serialize(v, JsonOptions).GetHashCode(),
                v => v == null
                    ? new List<FooterHyperLink>()
                    : JsonSerializer.Deserialize<List<FooterHyperLink>>(JsonSerializer.Serialize(v, JsonOptions), JsonOptions) ?? new List<FooterHyperLink>());

            builder.Property(x => x.HyperLinks)
                .HasConversion(
                    v => JsonSerializer.Serialize(v ?? new List<FooterHyperLink>(), JsonOptions),
                    v => string.IsNullOrWhiteSpace(v)
                        ? new List<FooterHyperLink>()
                        : JsonSerializer.Deserialize<List<FooterHyperLink>>(v, JsonOptions) ?? new List<FooterHyperLink>())
                .HasColumnType("nvarchar(max)")
                .HasDefaultValueSql("'[]'")
                .Metadata.SetValueComparer(comparer);
        }
    }
}
