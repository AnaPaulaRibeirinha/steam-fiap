using FCG.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FCG.Infrastructure;

public sealed class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public const string UniqueOwnership = "UX_Purchases_UserId_GameId";

    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.ToTable("Purchases", table => table.HasCheckConstraint("CK_Purchases_Price",
            "\"OriginalPrice\" >= 0 AND \"DiscountAmount\" >= 0 AND \"Amount\" >= 0 AND \"Amount\" = \"OriginalPrice\" - \"DiscountAmount\""));
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.HasOne<User>().WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(p => new { p.UserId, p.GameId }).IsUnique().HasDatabaseName(UniqueOwnership);
        builder.HasIndex(p => new { p.UserId, p.PurchasedAt });
        builder.Property(p => p.OriginalPrice).HasPrecision(12, 2);
        builder.Property(p => p.DiscountAmount).HasPrecision(12, 2);
        builder.Property(p => p.Amount).HasPrecision(12, 2);
    }
}
