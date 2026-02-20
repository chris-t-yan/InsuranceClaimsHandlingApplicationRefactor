using DTOs;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;


namespace Claims.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ClaimsController : ControllerBase
    {
        private readonly ILogger<ClaimsController> _logger;
        private readonly IClaimService _claimService;

        public ClaimsController(ILogger<ClaimsController> logger, IClaimService claimService)
        {
            _logger = logger;
            _claimService = claimService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClaimDto>>> GetAllAsync()
        {
            try
            {
                var claims = await _claimService.GetAllClaimsAsync();
                return Ok(claims);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve all claims");
                throw;
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClaimDto>> GetByIdAsync(string id)
        {
            try
            {
                var claim = await _claimService.GetClaimByIdAsync(id);

                if (claim == null)
                {
                    _logger.LogWarning($"Claim not found with ID: {id}");
                    return NotFound();
                }

                return Ok(claim);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to retrieve claim with ID: {id}");
                throw;
            }
        }

        [HttpPost]
        public async Task<ActionResult<ClaimDto>> AddItemAsync([FromBody] CreateClaimDto claimDto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning($"$Invalid model state for claim creation: {ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)}");
                return BadRequest(ModelState);
            }

            try
            {
                var createdClaim = await _claimService.CreateClaimAsync(claimDto);
                return Ok(createdClaim);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to create claim with name: {claimDto?.Name}, CoverId: {claimDto?.CoverId}");
                throw;
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteItemAsync(string id)
        {
            try
            {
                var claim = await _claimService.GetClaimByIdAsync(id);
                if (claim == null)
                {
                    _logger.LogWarning($"Claim not found for deletion with ID: {id}");
                    return NotFound();
                }

                await _claimService.DeleteClaimAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to delete claim with ID: {id}");
                throw;
            }
        }
    }
}
