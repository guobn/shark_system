using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PreFoodTraceabilitySystem.Api.Data;
using PreFoodTraceabilitySystem.Api.Dtos.Warehouse;
using PreFoodTraceabilitySystem.Api.Enums;

namespace PreFoodTraceabilitySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(UserRole.Producer))]
public class ProducerWarehouseController(TraceabilityDbContext dbContext) : ControllerBase
{
    [HttpGet("raw-materials")]
    public async Task<ActionResult<IEnumerable<ProducerRawMaterialStockResponse>>> GetRawMaterials(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var items = await dbContext.ProducerRawMaterialStocks
            .AsNoTracking()
            .Where(x => x.ProducerUserId == userId.Value)
            .OrderByDescending(x => x.ReceivedAt)
            .Select(x => new ProducerRawMaterialStockResponse
            {
                Id = x.Id,
                BatchNumber = x.BatchNumber,
                Name = x.Name,
                Variety = x.Variety,
                Category = x.Category,
                OriginPlace = x.OriginPlace,
                Specification = x.Specification,
                Quantity = x.Quantity,
                Status = x.Status,
                PesticideTestReport = x.PesticideTestReport,
                StorageCondition = x.StorageCondition,
                ShelfLife = x.ShelfLife,
                Description = x.Description,
                ReceivedAt = x.ReceivedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("raw-materials/{id:guid}")]
    public async Task<ActionResult<ProducerRawMaterialStockResponse>> GetRawMaterialDetail(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var item = await dbContext.ProducerRawMaterialStocks
            .AsNoTracking()
            .Where(x => x.ProducerUserId == userId.Value && x.Id == id)
            .Select(x => new ProducerRawMaterialStockResponse
            {
                Id = x.Id,
                BatchNumber = x.BatchNumber,
                Name = x.Name,
                Variety = x.Variety,
                Category = x.Category,
                OriginPlace = x.OriginPlace,
                Specification = x.Specification,
                Quantity = x.Quantity,
                Status = x.Status,
                PesticideTestReport = x.PesticideTestReport,
                StorageCondition = x.StorageCondition,
                ShelfLife = x.ShelfLife,
                Description = x.Description,
                ReceivedAt = x.ReceivedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    private Guid? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var userId) ? userId : null;
    }
}
