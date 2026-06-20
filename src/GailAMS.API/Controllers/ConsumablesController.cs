using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Consumable;
using GailAMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GailAMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ConsumablesController(IConsumableService svc) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest req, [FromQuery] int? assetTypeId, [FromQuery] int? storeId)
        => Ok(await svc.GetAllAsync(req, assetTypeId, storeId));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) => Ok(await svc.GetByIdAsync(id));

    [HttpGet("distinct-types")]
    public async Task<IActionResult> DistinctTypes([FromQuery] int? assetTypeId) => Ok(await svc.GetDistinctTypesAsync(assetTypeId));

    [HttpGet("distinct-makes")]
    public async Task<IActionResult> DistinctMakes([FromQuery] int? assetTypeId, [FromQuery] string? type) => Ok(await svc.GetDistinctMakesAsync(assetTypeId, type));

    [HttpGet("distinct-models")]
    public async Task<IActionResult> DistinctModels([FromQuery] int? assetTypeId, [FromQuery] string? type, [FromQuery] string? make)
        => Ok(await svc.GetDistinctModelsAsync(assetTypeId, type, make));

    [HttpGet("{id}/stock")]
    public async Task<IActionResult> StockInfo(int id) => Ok(await svc.GetStockInfoAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateConsumableRequest req) => Ok(await svc.CreateAsync(req));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateConsumableRequest req) => Ok(await svc.UpdateAsync(id, req));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) => Ok(await svc.DeleteAsync(id));
}
