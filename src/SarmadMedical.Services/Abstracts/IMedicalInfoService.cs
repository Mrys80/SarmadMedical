using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.MedicalInfo;

namespace SarmadMedical.Services.Abstracts;

public interface IMedicalInfoService
{
    Task<DataResult<MedicalInfoDto>> SetMedicalInfo(MedicalInfoAddDto medicalInfoAddDto, CurrentUserDto currentUser, CancellationToken cancellationToken);
    Task<DataResult<MedicalInfoDto>> GetMedicalInfoById(CurrentUserDto currentUser, CancellationToken cancellationToken);
    
    Task<DataResult<MedicalInfoCompleteDto>> GetMedicalInfoByUserId(int userId, CancellationToken cancellationToken);

}