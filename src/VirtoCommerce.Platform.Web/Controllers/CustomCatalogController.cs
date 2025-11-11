using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Threading.Tasks;
using VirtoCommerce.CatalogModule.Core.Model.Search;
using VirtoCommerce.CatalogModule.Core.Search;

namespace VirtoCommerce.Platform.Web.Controllers
{
    [ApiController]
    [Route("api/custom/catalog")]
    public class CustomCatalogController : ControllerBase
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public CustomCatalogController(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        [HttpGet("{catalogId}/categories")]
        public async Task<IActionResult> GetCategories(string catalogId)
        {
            using var scope = _scopeFactory.CreateScope();
            var categorySearchService = scope.ServiceProvider.GetRequiredService<ICategorySearchService>();

            var criteria = new CategorySearchCriteria
            {
                CatalogId = catalogId,
                Take = 50,
                ResponseGroup = "withChildren"
            };

            var result = await categorySearchService.SearchAsync(criteria);

            var data = result.Results.Select(c => new
            {
                c.Id,
                c.Name,
                c.Code,
                c.CatalogId,
                c.ParentId,
                c.IsActive,
                c.IsVirtual,
                c.CreatedDate,
                c.ModifiedDate,
                c.CreatedBy,
                c.ModifiedBy
            });

            return Ok(new
            {
                catalogId,
                total = result.TotalCount,
                categories = data
            });
        }
    }
}