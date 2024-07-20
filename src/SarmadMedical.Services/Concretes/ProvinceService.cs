using Mapster;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto.Cities;
using SarmadMedical.Entities.Dto.Provinces;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class ProvinceService(IRepository<Province> provinceRepository , IRepository<City>cityRepository) : IProvinceService ,ICityService ,IScopedDependency
{
    public async Task<ListResult<List<ProvinceDto>>> GetAllProvinces(CancellationToken cancellationToken)
    {
        var provinces = await provinceRepository.GetListAsync(
            p => p.IsDeleted == false,
            cancellationToken: cancellationToken);

        var pDtos = provinces.Adapt<List<ProvinceDto>>();

        return new SuccessListResult<List<ProvinceDto>>(pDtos);
    }

    public async Task<ListResult<List<CityDto>>> GetAllCities(int provinceId, CancellationToken cancellationToken)
    {
        var cities = await cityRepository.GetListAsync(
            c => c.IsDeleted == false && c.ProvinceId == provinceId,
            cancellationToken: cancellationToken
        );

        var cityDtos = cities.Adapt<List<CityDto>>();

        return new SuccessListResult<List<CityDto>>(cityDtos);
    }
}