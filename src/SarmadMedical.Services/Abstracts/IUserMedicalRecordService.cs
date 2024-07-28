using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.UserMedicalRecord;

namespace SarmadMedical.Services.Abstracts;

public interface IUserMedicalRecordService
{
    Task<DataResult<UserMedicalRecordDto>> AddUserMedicalRecord(UserMedicalRecordAddDto userMedicalRecordAddDto,CurrentUserDto currentUser , CancellationToken cancellationToken);
        
    Task<DataResult<UserMedicalRecordDto>> UpdateUserMedicalRecord(UserMedicalRecordUpdateDto userMedicalRecordUpdateDto, CancellationToken cancellationToken);
    
    Task<DataResult<UserMedicalRecordDto>> GetUserMedicalRecords(CurrentUserDto currentUserDto,CancellationToken cancellationToken);
    
    Task<DataResult<UserMedicalRecordDto>> GetUserMedicalRecordByUserId(int id, CancellationToken cancellationToken);
    
    Task<Result> DeleteUserMedicalRecord(int id, CancellationToken cancellationToken);
}