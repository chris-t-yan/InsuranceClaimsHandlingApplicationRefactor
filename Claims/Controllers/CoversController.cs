using Domain.Enums;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace Claims.Controllers;

[ApiController]
[Route("[controller]")]
public class CoversController : ControllerBase
{
    private readonly ILogger<CoversController> _logger;
    private readonly ICoverService _coverService;

    public CoversController(ICoverService coverService, ILogger<CoversController> logger)
    {
        _coverService = coverService ?? throw new ArgumentNullException(nameof(coverService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [HttpPost("compute")]
    public ActionResult<decimal> ComputePremiumAsync(DateTime startDate, DateTime endDate, CoverType coverType)
    {
        if (endDate <= startDate)
        {
            _logger.LogWarning($"Invalid date range for premium computation: StartDate={startDate}, EndDate={endDate}");
            return BadRequest("End date must be after start date");
        }

        try
        {
            var premium = _coverService.ComputePremium(startDate, endDate, coverType);
            return Ok(premium);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to compute premium for StartDate={startDate}, EndDate={endDate}, CoverType={coverType}");
            throw;
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CoverDto>>> GetAllAsync()
    {
        try
        {
            var covers = await _coverService.GetAllCoversAsync();
            return Ok(covers);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve all covers");
            throw;
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CoverDto>> GetByIdAsync(string id)
    {
        try
        {
            var cover = await _coverService.GetCoverByIdAsync(id);

            if (cover == null)
            {
                _logger.LogWarning($"Cover not found with ID: {id}");
                return NotFound();
            }

            return Ok(cover);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to retrieve cover with ID: {id}");
            throw;
        }
    }

    [HttpPost]
    public async Task<ActionResult<CoverDto>> CreateAsync([FromBody] CreateCoverDto coverDto)
    {
        if (!ModelState.IsValid)
        {
            _logger.LogWarning($"Invalid model state for cover creation: {ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)}");
            return BadRequest(ModelState);
        }

        try
        {
            var createdCover = await _coverService.CreateCoverAsync(coverDto);
            return Ok(createdCover);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to create cover with StartDate={coverDto?.StartDate}, EndDate={coverDto?.EndDate}, Type={coverDto?.Type}");
            throw;
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAsync(string id)
    {
        try
        {
            var cover = await _coverService.GetCoverByIdAsync(id);
            if (cover == null)
            {
                _logger.LogWarning($"Cover not found for deletion with ID: {id}");
                return NotFound();
            }

            await _coverService.DeleteCoverAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to delete cover with ID: {id}");
            throw;
        }
    }
}
