using Market.Domain.Common;

namespace Market.Domain.Entities.Catalog;

/// <summary>
/// Paket proizvoda (roditelj). Stavke paketa dodaje student (zadatak 1).
/// </summary>
public class ProductBundleEntity : BaseEntity
{
    public required string Code { get; set; }

    public required string Name { get; set; }

    /// <summary>Popust u procentima (cijeli broj).</summary>
    public int DiscountPercent { get; set; }

    /// <summary>Broj stavki paketa.</summary>
    public int ItemsCount { get; set; }

    /// <summary>Zbir iznosa stavki bez popusta.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Cijena paketa nakon popusta.</summary>
    public decimal BundlePrice { get; set; }

    // TODO (student, zadatak 1): kolekcija stavki paketa.

    public static class Constraints
    {
        public const int CodeMaxLength = 20;
        public const int NameMaxLength = 200;
    }
}
