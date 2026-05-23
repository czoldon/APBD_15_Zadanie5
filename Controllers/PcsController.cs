using Microsoft.AspNetCore.Mvc;
using PcManager.DTOs;
using PcManager.Services;

namespace PcManager.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PcListDto>>> GetAll()
    {
        var result = await _pcService.GetAllAsync();
        return Ok(result);
    }
    
    [HttpGet("{id}/components")]
    public async Task<ActionResult<PcDetailDto>> GetByIdWithComponents(int id)
    {
        var result = await _pcService.GetByIdWithComponentsAsync(id);
        if (result == null)
            return NotFound($"PC with id {id} was not found.");

        return Ok(result);
    }
    
    [HttpPost]
    public async Task<ActionResult<PcListDto>> Create([FromBody] CreatePcDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await _pcService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetByIdWithComponents), new { id = created.Id }, created);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePcDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = await _pcService.UpdateAsync(id, dto);
        if (!updated)
            return NotFound($"PC with id {id} was not found.");

        return Ok();
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeleteAsync(id);
        if (!deleted)
            return NotFound($"PC with id {id} was not found.");

        return NoContent();
    }
}
