using DatabaseApi.Models.Dtos;
using DatabaseApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseApi.Controllers;

[ApiController]
[Route("venues")]
[Produces("application/json")]
public class VenuesController(IVenueRepository venueRepository) : ControllerBase
{
    /// <summary>Lists venues that belong to the Aventura ecosystem.</summary>
    [HttpGet("aventura")]
    [ProducesResponseType(typeof(IReadOnlyList<VenueDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAventuraVenues()
    {
        var result = await venueRepository.GetAventuraVenuesAsync();
        return Ok(result);
    }
}
