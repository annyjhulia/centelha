using DatabaseApi.Models.Dtos;

namespace DatabaseApi.Repositories;

public interface IVenueRepository
{
    Task<IReadOnlyList<VenueDto>> GetAventuraVenuesAsync();
}
