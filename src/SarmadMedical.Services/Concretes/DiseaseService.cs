using Mapster;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Disease;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class DiseaseService(IRepository<Disease> diseaseRepository) : IDiseaseService , IScopedDependency
{
    public async Task<DataResult<DiseaseDto>> AddDisease(DiseaseAddDto diseaseAddDto, CurrentUserDto currentUser, CancellationToken cancellationToken)
    {
        var disease = new Disease
        {
            Title = diseaseAddDto.Title,
            RegDate = DateTime.Now,
            RegUserId = currentUser.UserId,
            IsDeleted = false
        };
        await diseaseRepository.AddAsync(disease, cancellationToken);

        var diseaseDto = disease.Adapt<DiseaseDto>();

        return new SuccessDataResult<DiseaseDto>(diseaseDto);
    }

    public async Task<DataResult<DiseaseDto>> UpdateDisease(DiseaseUpdateDto diseaseUpdateDto, CancellationToken cancellationToken)
    {
        var disease = await diseaseRepository.GetAsync(
            d =>
                d.Id == diseaseUpdateDto.Id &&
                d.IsDeleted == false,
        cancellationToken);

        disease.Id = diseaseUpdateDto.Id;

        await diseaseRepository.UpdateAsync(disease, cancellationToken);

        var diseaseDto = disease.Adapt<DiseaseDto>();

        return new SuccessDataResult<DiseaseDto>(diseaseDto);
    }

    public async Task<ListResult<List<DiseaseDto>>> GetAllDiseases(CancellationToken cancellationToken)
    {
        var disease = await diseaseRepository.GetListAsync(
            d =>
                d.IsDeleted == false,cancellationToken: cancellationToken);

        var diseaseDtos = disease.Adapt<List<DiseaseDto>>();

        return new SuccessListResult<List<DiseaseDto>>(diseaseDtos);
    }

    public async Task<Result> DeleteDisease(int id, CancellationToken cancellationToken)
    {
        var disease = await diseaseRepository.GetAsync(
            d =>
                d.Id == id &&
                d.IsDeleted == false,
            cancellationToken);

        disease.IsDeleted = true;

        await diseaseRepository.UpdateAsync(disease, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }
}