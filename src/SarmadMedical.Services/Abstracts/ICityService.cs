using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto.Cities;

namespace SarmadMedical.Services.Abstracts;

public interface ICityService
{
    Task<ListResult<List<CityDto>>> GetAllCities(int provinceId,CancellationToken cancellationToken);
}