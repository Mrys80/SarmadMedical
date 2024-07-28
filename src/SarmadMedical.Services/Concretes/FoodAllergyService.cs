using Mapster;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.FoodAllergy;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class FoodAllergyService (IRepository<FoodAllergy> foodAllergyRepository) : IFoodAllergyService , IScopedDependency
{
    public async Task<DataResult<FoodAllergyDto>> AddFoodAllergy(FoodAllergyAddDto foodAllergyAddDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var foodAllergy = new FoodAllergy
        {
            Title = foodAllergyAddDto.Title,
            RegDate = DateTime.Now,
            RegUserId = currentUser.UserId,
            IsDeleted = false
        };
        await foodAllergyRepository.AddAsync(foodAllergy, cancellationToken);

        var foodAllergyDto = foodAllergy.Adapt<FoodAllergyDto>();

        return new SuccessDataResult<FoodAllergyDto>(foodAllergyDto);
    }

    public async Task<DataResult<FoodAllergyDto>> UpdateFoodAllergy(FoodAllergyUpdateDto foodAllergyUpdateDto, CancellationToken cancellationToken)
    {
        var foodAllergy = await foodAllergyRepository.GetAsync(
            d =>
                d.Id == foodAllergyUpdateDto.Id &&
                d.IsDeleted == false,
            cancellationToken);

        foodAllergy.Id = foodAllergyUpdateDto.Id;

        await foodAllergyRepository.UpdateAsync(foodAllergy, cancellationToken);

        var foodAllergyDto = foodAllergy.Adapt<FoodAllergyDto>();

        return new SuccessDataResult<FoodAllergyDto>(foodAllergyDto);
    }

    public async Task<ListResult<List<FoodAllergyDto>>> GetAllFoodAllergies(CancellationToken cancellationToken)
    {
        var foodAllergy = await foodAllergyRepository.GetListAsync(
            d =>
                d.IsDeleted == false,cancellationToken: cancellationToken);

        var foodAllergyDtos = foodAllergy.Adapt<List<FoodAllergyDto>>();

        return new SuccessListResult<List<FoodAllergyDto>>(foodAllergyDtos);
    }

    public async Task<Result> DeleteFoodAllergy(int id, CancellationToken cancellationToken)
    {
        var foodAllergy = await foodAllergyRepository.GetAsync(
            d =>
                d.Id == id &&
                d.IsDeleted == false,
            cancellationToken);

        foodAllergy.IsDeleted = true;

        await foodAllergyRepository.UpdateAsync(foodAllergy, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }
}