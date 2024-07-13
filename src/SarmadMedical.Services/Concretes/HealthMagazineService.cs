using Mapster;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.HealthMgazine;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class HealthMagazineService : IHealthMagazineService, IScopedDependency
{
    private readonly IRepository<HealthMagazine> _healthMagazineRepository;

    public HealthMagazineService(IRepository<HealthMagazine> healthMagazineRepository)
    {
        _healthMagazineRepository = healthMagazineRepository;
    }

    public async Task<DataResult<HealthMagazineDto>> AddHealthMagazine(HealthMagazineAddDto healthMagazineAddDto,
        CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var healthMagazine = new HealthMagazine
        {
            Title = healthMagazineAddDto.Title,
            Text = healthMagazineAddDto.Text,
            HealthMagazineCategoryId = healthMagazineAddDto.HealthMagazineCategoryId,
            ImageId = healthMagazineAddDto.ImageId,
            Hashtags = healthMagazineAddDto.Hashtags,
            RegUserId = currentUser.UserId,
            RegDate = DateTime.Now,
            IsDeleted = false
        };

        await _healthMagazineRepository.AddAsync(healthMagazine, cancellationToken);

        var healthMagazineDto = healthMagazine.Adapt<HealthMagazineDto>();

        return new SuccessDataResult<HealthMagazineDto>(healthMagazineDto);
    }

    public async Task<DataResult<HealthMagazineDto>> UpdateHealthMagazine(
        HealthMagazineUpdateDto healthMagazineUpdateDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var healthMagazine = await _healthMagazineRepository.GetAsync(
            hm =>
                hm.Id == healthMagazineUpdateDto.Id &&
                hm.IsDeleted == false,
            cancellationToken
        );

        healthMagazine.Title = healthMagazineUpdateDto.Title;
        healthMagazine.ImageId = healthMagazineUpdateDto.ImageId;
        healthMagazine.Text = healthMagazineUpdateDto.Text;
        healthMagazine.HealthMagazineCategoryId = healthMagazineUpdateDto.HealthMagazineCategoryId;
        healthMagazine.Hashtags = healthMagazineUpdateDto.Hashtags;


        await _healthMagazineRepository.UpdateAsync(healthMagazine, cancellationToken);

        var hmDto = healthMagazine.Adapt<HealthMagazineDto>();

        return new SuccessDataResult<HealthMagazineDto>(hmDto);
    }

    public async Task<ListResult<List<HealthMagazinesDto>>> GetAllHealthMagazines(
        HealthMagazineGetDto healthMagazineGetDto, CancellationToken cancellationToken)
    {
        var healthMagazines = await _healthMagazineRepository.GetListAsync(
            hm =>
                hm.IsDeleted == false &&
                hm.HealthMagazineCategoryId == healthMagazineGetDto.CategoryId,
            healthMagazineGetDto.Offset,
            healthMagazineGetDto.Limit,
            cancellationToken
        );

        var hmDtos = healthMagazines.Adapt<List<HealthMagazinesDto>>();

        return new SuccessListResult<List<HealthMagazinesDto>>(hmDtos);
    }

    public async Task<DataResult<HealthMagazineDto>> GetHealthMagazineById(int id, CancellationToken cancellationToken)
    {
        var healthMagazine = await _healthMagazineRepository.GetAsync(
            hm =>
                hm.Id == id &&
                hm.IsDeleted == false,
            cancellationToken
        );

        await _healthMagazineRepository.UpdateAsync(healthMagazine, cancellationToken);

        var hmDto = healthMagazine.Adapt<HealthMagazineDto>();

        return new SuccessDataResult<HealthMagazineDto>(hmDto);
    }

    public async Task<Result> DeleteHealthMagazine(int id, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var healthMgazine = await _healthMagazineRepository.GetAsync(
            hm =>
                hm.Id == id &&
                hm.IsDeleted == false,
            cancellationToken
        );

        healthMgazine.IsDeleted = true;

        await _healthMagazineRepository.UpdateAsync(healthMgazine, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }
}