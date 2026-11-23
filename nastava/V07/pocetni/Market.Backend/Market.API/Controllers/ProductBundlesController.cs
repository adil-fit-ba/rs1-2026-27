using Market.Application.Modules.Catalog.ProductBundles.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class ProductBundlesController(ISender sender) : ControllerBase
{
    // Lista traži prijavljenog korisnika (FallbackPolicy).
    [HttpGet]
    public async Task<PageResult<ListProductBundlesQueryDto>> List([FromQuery] ListProductBundlesQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    // TODO (student, zadatak 2): POST /ProductBundles, samo administrator, odgovor 201 s { id }.
}
