namespace Market.Application.Modules.Catalog.ProductBundles.Queries.List;

public sealed class ListProductBundlesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListProductBundlesQuery, PageResult<ListProductBundlesQueryDto>>
{
    public async Task<PageResult<ListProductBundlesQueryDto>> Handle(ListProductBundlesQuery request, CancellationToken ct)
    {
        // Najnoviji paketi prvi; ThenBy(Id) drži stabilan redoslijed za paging.
        var query = ctx.ProductBundles
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new ListProductBundlesQueryDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                DiscountPercent = x.DiscountPercent,
                ItemsCount = x.ItemsCount,
                TotalAmount = x.TotalAmount,
                BundlePrice = x.BundlePrice,
                CreatedAtUtc = x.CreatedAtUtc
            });

        return await PageResult<ListProductBundlesQueryDto>.FromQueryableAsync(query, request.Paging, ct);
    }
}
