using Mapster;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.DrugAllergy;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class DrugAllergyService (IRepository<DrugAllergy> drugAllergyRepository) : IDrugAllergyService , IScopedDependency
{
    public async Task<DataResult<DrugAllergyDto>> AddDrugAllergy(DrugAllergyAddDto drugAllergyAddDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var drugAllergy = new DrugAllergy
        {
            Tilte = drugAllergyAddDto.Title,
            RegDate = DateTime.Now,
            RegUserId = currentUser.UserId,
            IsDeleted = false
        };
        await drugAllergyRepository.AddAsync(drugAllergy, cancellationToken);

        var drugAllergyDto = drugAllergy.Adapt<DrugAllergyDto>();

        return new SuccessDataResult<DrugAllergyDto>(drugAllergyDto);
    }

    public async Task<DataResult<DrugAllergyDto>> UpdateDrugAllergy(DrugAllergyUpdateDto drugAllergyUpdateDto, CancellationToken cancellationToken)
    {
        var drugAllergy = await drugAllergyRepository.GetAsync(
            d =>
                d.Id == drugAllergyUpdateDto.Id &&
                d.IsDeleted == false,
            cancellationToken);

        drugAllergy.Id = drugAllergyUpdateDto.Id;

        await drugAllergyRepository.UpdateAsync(drugAllergy, cancellationToken);

        var drugAllergyDto = drugAllergy.Adapt<DrugAllergyDto>();

        return new SuccessDataResult<DrugAllergyDto>(drugAllergyDto);
    }

    public async Task<ListResult<List<DrugAllergyDto>>> GetAllDrugAllergies(CancellationToken cancellationToken)
    {
        var drugAllergy = await drugAllergyRepository.GetListAsync(
            d =>
                d.IsDeleted == false,cancellationToken: cancellationToken);

        var drugAllergyDtos = drugAllergy.Adapt<List<DrugAllergyDto>>();

        return new SuccessListResult<List<DrugAllergyDto>>(drugAllergyDtos);
    }

    public async Task<Result> DeleteDrugAllergy(int id, CancellationToken cancellationToken)
    {
        var drugAllergy = await drugAllergyRepository.GetAsync(
            d =>
                d.Id == id &&
                d.IsDeleted == false,
            cancellationToken);

        drugAllergy.IsDeleted = true;

        await drugAllergyRepository.UpdateAsync(drugAllergy, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }
}