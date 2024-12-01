using Mapster;
using Microsoft.EntityFrameworkCore;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.HealthMgazine;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class HealthMagazineService(IRepository<HealthMagazine> healthMagazineRepository)
    : IHealthMagazineService, IScopedDependency
{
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

        await healthMagazineRepository.AddAsync(healthMagazine, cancellationToken);

        var healthMagazineDto = healthMagazine.Adapt<HealthMagazineDto>();

        return new SuccessDataResult<HealthMagazineDto>(healthMagazineDto);
    }

    public async Task<DataResult<HealthMagazineDto>> UpdateHealthMagazine(
        HealthMagazineUpdateDto healthMagazineUpdateDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var healthMagazine = await healthMagazineRepository.GetAsync(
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


        await healthMagazineRepository.UpdateAsync(healthMagazine, cancellationToken);

        var hmDto = healthMagazine.Adapt<HealthMagazineDto>();

        return new SuccessDataResult<HealthMagazineDto>(hmDto);
    }

    public async Task<ListResult<List<HealthMagazinesDto>>> GetAllHealthMagazines(
        HealthMagazineGetDto healthMagazineGetDto, CancellationToken cancellationToken)
    {
        var query = healthMagazineRepository.TableNoTracking
            .Where(hb => hb.IsDeleted == false && hb.HealthMagazineCategoryId == healthMagazineGetDto.CategoryId);

        if (!string.IsNullOrEmpty(healthMagazineGetDto.Search))
        {
            query = query.Where(hb =>
                hb.Title.Contains(healthMagazineGetDto.Search));
        }

        query = query.Skip(healthMagazineGetDto.Offset).Take(healthMagazineGetDto.Limit);


        var healthMagazines = await query.ToListAsync(cancellationToken);

        var hmDtos = healthMagazines.Adapt<List<HealthMagazinesDto>>();

        return new SuccessListResult<List<HealthMagazinesDto>>(hmDtos);
    }

    public async Task<DataResult<HealthMagazineDto>> GetHealthMagazineById(int id, CancellationToken cancellationToken)
    {
        var healthMagazine = await healthMagazineRepository.GetAsync(
            hm =>
                hm.Id == id &&
                hm.IsDeleted == false,
            cancellationToken
        );
        
        var hmDto = healthMagazine.Adapt<HealthMagazineDto>();

        return new SuccessDataResult<HealthMagazineDto>(hmDto);
    }

    public async Task<Result> DeleteHealthMagazine(int id, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var healthMgazine = await healthMagazineRepository.GetAsync(
            hm =>
                hm.Id == id &&
                hm.IsDeleted == false,
            cancellationToken
        );

        healthMgazine.IsDeleted = true;

        await healthMagazineRepository.UpdateAsync(healthMgazine, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }

    public async Task<ListResult<List<HealthMagazineDto>>> GetNewestHealthMag(CancellationToken cancellationToken)
    {
        var healthBanks = await healthMagazineRepository.TableNoTracking
            .Where(hb => !hb.IsDeleted)
            .OrderByDescending(hb => hb.RegDate)
            .Take(5)
            .ToListAsync(cancellationToken);
        
        var hbDtos = healthBanks.Adapt<List<HealthMagazineDto>>();

        return new SuccessListResult<List<HealthMagazineDto>>(hbDtos);
    }
}