using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Asset;
using GailAMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GailAMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AssetsController(IAssetService svc) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest req, [FromQuery] int? assetTypeId,
        [FromQuery] int? storeId, [FromQuery] string? status)
        => Ok(await svc.GetAllAsync(req, assetTypeId, storeId, status));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) => Ok(await svc.GetByIdAsync(id));

    [HttpGet("available")]
    public async Task<IActionResult> Available([FromQuery] int? assetTypeId, [FromQuery] string? make, [FromQuery] string? model)
        => Ok(await svc.GetAvailableAsync(assetTypeId, make, model));

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateAssetRequest req, IFormFile? assetImage, IFormFile? serialNoImage)
        => Ok(await svc.CreateAsync(req, assetImage, serialNoImage));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] UpdateAssetRequest req, IFormFile? assetImage, IFormFile? serialNoImage)
        => Ok(await svc.UpdateAsync(id, req, assetImage, serialNoImage));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) => Ok(await svc.DeleteAsync(id));

    [HttpPost("{id}/barcode")]
    public async Task<IActionResult> GenerateBarcode(int id) => Ok(await svc.GenerateBarcodeAsync(id));
}
