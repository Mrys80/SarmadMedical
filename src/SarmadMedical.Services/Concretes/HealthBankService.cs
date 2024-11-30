using Mapster;
using Microsoft.EntityFrameworkCore;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.HealthBank;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class HealthBankService(
    IRepository<HealthBank> healthBankRepository,
    IRepository<HealthBankCategory> healthBankCategoryRepository) : IHealthBankService, IScopedDependency
{
    public async Task<DataResult<HealthBankDto>> AddHealthBank(HealthBankAddDto healthBankAddDto,
        CurrentUserDto currentUser, CancellationToken cancellationToken)
    {
        var healthBank = new HealthBank
        {
            Address = healthBankAddDto.Address,
            Description = healthBankAddDto.Description,
            Title = healthBankAddDto.Title,
            ImageId = healthBankAddDto.ImageId,
            PhoneNumber = healthBankAddDto.PhoneNumber,
            HealthBankCategoryId = healthBankAddDto.HealthBankCategoryId,
            Latitude = healthBankAddDto.latitude,
            Longitude = healthBankAddDto.Longitude,
            RegUserId = currentUser.UserId,
            RegDate = DateTime.Now,
            IsDeleted = false
        };

        await healthBankRepository.AddAsync(healthBank, cancellationToken);

        var healthBankDto = healthBank.Adapt<HealthBankDto>();

        return new SuccessDataResult<HealthBankDto>(healthBankDto);
    }

    public async Task<DataResult<HealthBankDto>> UpdateHealthBank(HealthBankUpdateDto healthBankUpdateDto,
        CurrentUserDto currentUserDto, CancellationToken cancellationToken)
    {
        var healthBank = await healthBankRepository.GetAsync(
            hb =>
                hb.Id == healthBankUpdateDto.Id &&
                hb.IsDeleted == false,
            cancellationToken);

        healthBank.Address = healthBankUpdateDto.Address;
        healthBank.Description = healthBankUpdateDto.Description;
        healthBank.Title = healthBankUpdateDto.Title;
        healthBank.PhoneNumber = healthBankUpdateDto.PhoneNumber;
        healthBank.Latitude = healthBankUpdateDto.latitude;
        healthBank.Longitude = healthBankUpdateDto.Longitude;
        healthBank.HealthBankCategoryId = healthBankUpdateDto.HealthBankCategoryId;
        healthBank.ImageId = healthBankUpdateDto.ImageId;

        await healthBankRepository.UpdateAsync(healthBank, cancellationToken);

        var hbDto = healthBank.Adapt<HealthBankDto>();

        return new SuccessDataResult<HealthBankDto>(hbDto);
    }

    public async Task<ListResult<List<HealthBankDto>>> GetAllHealthBanks(HealthBankGetDto healthBankGetDto,
        CancellationToken cancellationToken)
    {
        var query = healthBankRepository.TableNoTracking
            .Where(hb => hb.IsDeleted == false && hb.HealthBankCategoryId == healthBankGetDto.CategoryId);

        if (!string.IsNullOrEmpty(healthBankGetDto.Search))
        {
            query = query.Where(hb =>
                hb.Title.Contains(healthBankGetDto.Search) ||
                hb.Description.Contains(healthBankGetDto.Search));
        }

        if (healthBankGetDto.ProvinceId.HasValue)
        {
            query = query.Where(hb => hb.ProvinceId == healthBankGetDto.ProvinceId.Value);
        }

        if (healthBankGetDto.CityId.HasValue)
        {
            query = query.Where(hb => hb.CityId == healthBankGetDto.CityId.Value);
        }

        query = query.Skip(healthBankGetDto.Offset).Take(healthBankGetDto.Limit);

        var healthBanks = await query.ToListAsync(cancellationToken);

        var hbDtos = healthBanks.Adapt<List<HealthBankDto>>();

        return new SuccessListResult<List<HealthBankDto>>(hbDtos);
    }

    public async Task<DataResult<HealthBankCompleteDto>> GetHealthBankById(int id, CancellationToken cancellationToken)
    {
        var healthBank = await healthBankRepository.GetAsync(
            hb =>
                hb.Id == id &&
                hb.IsDeleted == false,
            cancellationToken
        );

        var hbDto = healthBank.Adapt<HealthBankCompleteDto>();

        return new SuccessDataResult<HealthBankCompleteDto>(hbDto);
    }

    public async Task<ListResult<List<HealthBankCategorySummaryDto>>> GetHealthBankCategorySummaries(
        CancellationToken cancellationToken)
    {
        var healthBankCategorySummaries = await (
            from category in healthBankCategoryRepository.TableNoTracking
            join bank in healthBankRepository.TableNoTracking
                on category.Id equals bank.HealthBankCategoryId into bankGroup
            from subBank in bankGroup.DefaultIfEmpty()
            where category.IsDeleted == false
            select new
            {
                category.Id,
                category.Title,
                category.ImageId,
                BankId = subBank != null ? subBank.Id : (int?)null
            }
        ).ToListAsync(cancellationToken);

        var result = healthBankCategorySummaries
            .GroupBy(x => new { x.Id, x.Title, x.ImageId })
            .Select(g => new HealthBankCategorySummaryDto
            {
                Id = g.Key.Id,
                Title = g.Key.Title,
                ImageId = g.Key.ImageId,
                Count = g.Count(x => x.BankId != null)
            })
            .ToList();

        return new SuccessListResult<List<HealthBankCategorySummaryDto>>(result);
    }

    public async Task<Result> DeleteHealthBank(int id, CurrentUserDto currentUserDto,
        CancellationToken cancellationToken)
    {
        var healthBank = await healthBankRepository.GetAsync(
            hb =>
                hb.Id == id &&
                hb.IsDeleted == false,
            cancellationToken
        );

        healthBank.IsDeleted = true;

        await healthBankRepository.UpdateAsync(healthBank, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }
}