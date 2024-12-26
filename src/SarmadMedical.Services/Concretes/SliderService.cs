using Mapster;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Slider;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class SliderService(IRepository<Slider> sliderRepository) : ISliderService, IScopedDependency
{
    public async Task<ListResult<List<SliderDto>>> GetSliders(CancellationToken cancellationToken)
    {
        var sliders = (await sliderRepository.GetListAsync(
                x => x.IsDeleted == false,
                cancellationToken: cancellationToken))
            .OrderBy(s => s.RowNum)
            .ToList();

        var slidersDto = sliders.Adapt<List<SliderDto>>();
        return new SuccessListResult<List<SliderDto>>(slidersDto);
    }

    public async Task<DataResult<SliderAddDto>> AddSlide(CurrentUserDto currentUser, SliderAddDto add,
        CancellationToken cancellationToken)
    {
        var slider = new Slider
        {
            ImageId = add.ImageId,
            RowNum = add.RowNum,
            IsDeleted = false,
            RegDate = DateTime.Now,
            RegUserId = currentUser.UserId
        };

        await sliderRepository.AddAsync(slider, cancellationToken);

        return new SuccessDataResult<SliderAddDto>(add);
    }
}