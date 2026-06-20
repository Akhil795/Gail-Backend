using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Asset;
using GailAMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GailAMS.API.Controllers;

[ApiController]
[Route("api/asset-types")]
[Authorize]
public class AssetTypesController(IAssetTypeService svc) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest req) => Ok(await svc.GetAllAsync(req));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) => Ok(await svc.GetByIdAsync(id));

    [HttpGet("dropdown")]
    public async Task<IActionResult> Dropdown() => Ok(await svc.GetDropdownAsync());

    [HttpGet("distinct-names")]
    public async Task<IActionResult> DistinctNames() => Ok(await svc.GetDistinctNamesAsync());

    [HttpGet("distinct-makes")]
    public async Task<IActionResult> DistinctMakes([FromQuery] string typeName) => Ok(await svc.GetDistinctMakesAsync(typeName));

    [HttpGet("distinct-models")]
    public async Task<IActionResult> DistinctModels([FromQuery] string typeName, [FromQuery] string make) => Ok(await svc.GetDistinctModelsAsync(typeName, make));

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateAssetTypeRequest req, IFormFile? image, IFormFile? document)
        => Ok(await svc.CreateAsync(req, image, document));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] UpdateAssetTypeRequest req, IFormFile? image, IFormFile? document)
        => Ok(await svc.UpdateAsync(id, req, image, document));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) => Ok(await svc.DeleteAsync(id));
}
