using SarmadMedical.Common.Entities.Dto;
using SarmadMedical.Common.Entities.Entities;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Doctors;
using SarmadMedical.Entities.Dto.User;

namespace SarmadMedical.Services.Abstracts;

public interface IUserService
{
    Task<DataResult<UserDto>> AddUser(UserAddDto userAddDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken);

    Task<DataResult<UserDto>> UpdateUser(UserUpdateDto userUpdateDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken);

    Task<DataResult<UserDto>> GetUser( CancellationToken cancellationToken);
    
    Task<DataResult<UserDto>> GetUserById(int id, CancellationToken cancellationToken);
    
    Task<ListResult<List<UserLiteDto>>> GetAllUsers(UserGetDto userGetDto , CancellationToken cancellationToken);
    

    Task<Result> DeleteUser(int id, CurrentUserDto currentUser, CancellationToken cancellationToken);
    
    Task<ListResult<List<DoctorsDto>>> GetAllDoctorsBySpecialityId(DoctorsGetDto doctorsGetDto , CancellationToken cancellationToken);

}