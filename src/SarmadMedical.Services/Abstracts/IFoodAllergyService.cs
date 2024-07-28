using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.FoodAllergy;

namespace SarmadMedical.Services.Abstracts;

public interface IFoodAllergyService 
{
    Task<DataResult<FoodAllergyDto>> AddFoodAllergy(FoodAllergyAddDto foodAllergyAddDto,CurrentUserDto currentUser , CancellationToken cancellationToken);
        
    Task<DataResult<FoodAllergyDto>> UpdateFoodAllergy(FoodAllergyUpdateDto foodAllergyUpdateDto, CancellationToken cancellationToken);
    
    Task<ListResult<List<FoodAllergyDto>>> GetAllFoodAllergies(CancellationToken cancellationToken);
    
    Task<Result> DeleteFoodAllergy(int id, CancellationToken cancellationToken);
}