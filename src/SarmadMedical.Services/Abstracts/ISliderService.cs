using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Common.Utilities.Security.Jwt;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Image;
using SarmadMedical.Entities.Dto.Slider;

namespace SarmadMedical.Services.Abstracts;

public interface ISliderService
{
    Task<ListResult<List<SliderDto>>> GetSliders(CancellationToken cancellationToken);
    Task<DataResult<SliderAddDto>> AddSlide(CurrentUserDto currentUser,SliderAddDto add, CancellationToken cancellationToken);
    
}