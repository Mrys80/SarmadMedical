using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.DrugAllergy;

namespace SarmadMedical.Services.Abstracts;

public interface IDrugAllergyService
{
    Task<DataResult<DrugAllergyDto>> AddDrugAllergy(DrugAllergyAddDto drugAllergyAddDto,CurrentUserDto currentUser , CancellationToken cancellationToken);
        
    Task<DataResult<DrugAllergyDto>> UpdateDrugAllergy(DrugAllergyUpdateDto drugAllergyUpdateDto, CancellationToken cancellationToken);
    
    Task<ListResult<List<DrugAllergyDto>>> GetAllDrugAllergies(CancellationToken cancellationToken);
    
    Task<Result> DeleteDrugAllergy(int id, CancellationToken cancellationToken);
}