using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto.Provinces;

namespace SarmadMedical.Services.Abstracts;

public interface IProvinceService
{
    Task<ListResult<List<ProvinceDto>>> GetAllProvinces(CancellationToken cancellationToken);
}