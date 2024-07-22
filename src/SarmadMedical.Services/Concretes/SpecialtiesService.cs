using Mapster;
using Microsoft.EntityFrameworkCore;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Specialties;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class SpecialtiesService (IRepository<Specialties> specialtiesRepository): ISpecialtiesService,IScopedDependency
{
    private readonly IRepository<Specialties> _specialtiesRepository = specialtiesRepository;


    public async Task<DataResult<SpecialtiesDto>> AddSpecialties(SpecialtiesAddDto specialtiesAddDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var specialties = new Specialties
        {
            ImageId = specialtiesAddDto.ImageId,
            Title = specialtiesAddDto.Title,
            RegUserId = currentUser.UserId,
            RegDate = DateTime.Now,
            IsDeleted = false
        };
        
        await specialtiesRepository.AddAsync(specialties , cancellationToken);

        var specialtiesDto = specialties.Adapt<SpecialtiesDto>();

        return new SuccessDataResult<SpecialtiesDto>(specialtiesDto);
    }

    public async Task<DataResult<SpecialtiesDto>> UpdateSpecialties(SpecialtiesUpdateDto specialtiesUpdateDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var specialties = await specialtiesRepository.GetAsync(
            s =>
                s.Id == specialtiesUpdateDto.Id &&
                s.IsDeleted == false);

        specialties.Title = specialtiesUpdateDto.Title;
        specialties.ImageId = specialtiesUpdateDto.ImageId;

        await specialtiesRepository.UpdateAsync(specialties, cancellationToken);

        var specialtiesDto = specialties.Adapt<SpecialtiesDto>();

        return new SuccessDataResult<SpecialtiesDto>();
    }

    public async Task<ListResult<List<SpecialtiesDto>>> GetAllSpecialties(SpecialtiesGetDto specialtiesGetDto, CancellationToken cancellationToken)
    {
        var query = specialtiesRepository.TableNoTracking
            .Where(s => s.IsDeleted == false);

        if (!string.IsNullOrEmpty(specialtiesGetDto.Search))
        {
            query = query.Where(s =>
                s.Title.Contains(specialtiesGetDto.Search));
        }

        query = query.Skip(specialtiesGetDto.Offset).Take(specialtiesGetDto.Limit);

        var specialties = await query.ToListAsync(cancellationToken);

        var specialtiesDtos = specialties.Adapt<List<SpecialtiesDto>>();

        return new SuccessListResult<List<SpecialtiesDto>>(specialtiesDtos);
        
    }

    public async Task<Result> DeleteSpecialties(int id, CurrentUserDto currentUser, CancellationToken cancellationToken)
    {
        var specialties = await specialtiesRepository.GetAsync(
            s =>
                s.Id == id &&
                s.IsDeleted == false,
            cancellationToken
        );

        specialties.IsDeleted = true;

        await specialtiesRepository.UpdateAsync(specialties, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }
}