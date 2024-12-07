using Mapster;
using Microsoft.EntityFrameworkCore;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Entities.Dto;
using SarmadMedical.Common.Entities.Entities;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Doctors;
using SarmadMedical.Entities.Dto.User;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class UserService(
    IRepository<User> userRepository,
    IRepository<Specialties> specialitiesRepository,
    IRepository<MedicalInfo> medicalInfoRepository
) : IUserService, IScopedDependency
{
    public async Task<DataResult<UserDto>> AddUser(UserAddDto userAddDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var user = new User
        {
            BirthDate = userAddDto.BirthDate,
            CardNumber = userAddDto.CardNumber,
            CityId = userAddDto.CityId,
            Credit = userAddDto.Credit,
            Email = userAddDto.Email,
            FatherName = userAddDto.FatherName,
            FirstName = userAddDto.FirstName,
            LastName = userAddDto.LastName,
            NationalCode = userAddDto.NationalCode,
            ProvinceId = userAddDto.ProvinceId,
            Gender = userAddDto.Gender,
            IsDeaf = userAddDto.IsDeaf,
            IsVisuallyImpaired = userAddDto.IsVisuallyImpaired,
            ImageProfileId = userAddDto.ImageProfileId,
            RegDate = DateTime.Now,
            RegUserId = currentUser.UserId,
            IsDeleted = false
        };
        await userRepository.AddAsync(user, cancellationToken);

        var userDto = user.Adapt<UserDto>();

        return new SuccessDataResult<UserDto>(userDto);
    }

    public async Task<DataResult<UserDto>> UpdateUser(UserUpdateDto userUpdateDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetAsync(
            u =>
                u.Id == userUpdateDto.Id &&
                u.IsDeleted == false,
            cancellationToken);

        user.Id = userUpdateDto.Id;
        user.FirstName = userUpdateDto.FirstName;
        user.LastName = userUpdateDto.LastName;
        user.FatherName = userUpdateDto.FatherName;
        user.NationalCode = userUpdateDto.NationalCode;
        user.ProvinceId = userUpdateDto.ProvinceId;
        user.CityId = userUpdateDto.CityId;
        user.Gender = userUpdateDto.Gender;
        user.BirthDate = userUpdateDto.BirthDate;
        user.Credit = userUpdateDto.Credit;
        user.Email = userUpdateDto.Email;
        user.IsDeaf = userUpdateDto.IsDeaf;
        user.IsVisuallyImpaired = userUpdateDto.IsVisuallyImpaired;
        user.ImageProfileId = userUpdateDto.ImageProfileId;
        user.CardNumber = userUpdateDto.CardNumber;

        await userRepository.UpdateAsync(user, cancellationToken);

        var userDto = user.Adapt<UserDto>();

        return new SuccessDataResult<UserDto>(userDto);
    }

    public async Task<DataResult<UserDto>> GetUser(CancellationToken cancellationToken)
    {
        var user = await userRepository.GetAsync(
            u =>
                u.IsDeleted == false,
            cancellationToken
        );

        var userDto = user.Adapt<UserDto>();

        return new SuccessDataResult<UserDto>(userDto);
    }

    public async Task<DataResult<UserDto>> GetUserById(int id, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetAsync(
            u =>
                u.Id == id &&
                u.IsDeleted == false,
            cancellationToken
        );

        var userDto = user.Adapt<UserDto>();

        return new SuccessDataResult<UserDto>(userDto);
    }

    public async Task<ListResult<List<UserLiteDto>>> GetAllUsers(UserGetDto userGetDto,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetListAsync(
            u =>
                u.IsDeleted == false, cancellationToken: cancellationToken);

        var userDtos = user.Adapt<List<UserLiteDto>>();

        return new SuccessListResult<List<UserLiteDto>>(userDtos);
    }

    public async Task<Result> DeleteUser(int id, CurrentUserDto currentUser, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetAsync(
            u =>
                u.Id == id &&
                u.IsDeleted == false,
            cancellationToken);

        user.IsDeleted = true;

        await userRepository.UpdateAsync(user, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }

    public async Task<ListResult<List<DoctorsDto>>> GetAllDoctorsBySpecialityId(DoctorsGetDto doctorsGetDto,
        CancellationToken cancellationToken)
    {
        var doctors = await (
                from medicalInfo in medicalInfoRepository.TableNoTracking
                join specialty in specialitiesRepository.TableNoTracking on medicalInfo.SpecialityId equals specialty.Id
                join user in userRepository.TableNoTracking on medicalInfo.UserId equals user.Id
                where
                    medicalInfo.SpecialityId == doctorsGetDto.SpecialityId &&
                    medicalInfo.IsDeleted == false &&
                    specialty.IsDeleted == false &&
                    user.IsDeleted == false
                select new DoctorsDto()
                {
                    UserId = user.Id,
                    FullName = user.FirstName + user.LastName,
                    SpecialityTitle = specialty.Title,
                    ImageId = user.ImageProfileId,
                    Rate = 4.5,
                    CommentsCount = 123,
                    CountOfVisit = 210
                }
            )
            .Skip(doctorsGetDto.Offset)
            .Take(doctorsGetDto.Limit)
            .ToListAsync(cancellationToken);


        return new SuccessListResult<List<DoctorsDto>>(doctors);
    }
}