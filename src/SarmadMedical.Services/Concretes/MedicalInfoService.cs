using Mapster;
using Microsoft.EntityFrameworkCore;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.ConsultingPlans;
using SarmadMedical.Entities.Dto.MedicalInfo;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class MedicalInfoService(
    IRepository<MedicalInfo> medicalInfoRepository,
    IRepository<ConsultingPlans> consultingPlansRepository,
    IRepository<City> cityRepository,
    IRepository<Province> provinceRepository,
    IRepository<SpecialityType> specialityTypeRepository,
    IRepository<Specialties> specialtiesRepository
) : IMedicalInfoService, IScopedDependency
{
    public async Task<DataResult<MedicalInfoDto>> SetMedicalInfo(MedicalInfoAddDto medicalInfoAddDto,
        CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var userMedicalInfo =
            await medicalInfoRepository.GetAsync(x => x.UserId == currentUser.UserId, cancellationToken);

        if (userMedicalInfo == null)
        {
            var consultingPlans = new ConsultingPlans
            {
                VoiceCalls = medicalInfoAddDto.ConsultingPlans.VoiceCalls,
                VideoCall = medicalInfoAddDto.ConsultingPlans.VideoCall,
                SMSConversation = medicalInfoAddDto.ConsultingPlans.SMSConversation,
            };

            await consultingPlansRepository.AddAsync(consultingPlans, cancellationToken);

            var medicalInfo = new MedicalInfo
            {
                UserId = currentUser.UserId,
                Biography = medicalInfoAddDto.Biography,
                CityId = medicalInfoAddDto.CityId,
                ClinicAddress = medicalInfoAddDto.ClinicAddress,
                ClinicPhoneNumber = medicalInfoAddDto.ClinicPhoneNumber,
                ConsultingPlansId = consultingPlans.Id,
                ImageCilinic = medicalInfoAddDto.ImageCilinic,
                Instagram = medicalInfoAddDto.Instagram,
                MedicalSystemCode = medicalInfoAddDto.MedicalSystemCode,
                SpecialityId = medicalInfoAddDto.SpecialityId,
                SpecialityTypeId = medicalInfoAddDto.SpecialTypeId,
                ProvinceId = medicalInfoAddDto.ProvinceId,
                RegDate = DateTime.Now,
                RegUserId = currentUser.UserId,
                IsDeleted = false
            };

            await medicalInfoRepository.AddAsync(medicalInfo, cancellationToken);
        }
        else
        {
            var consultingPlans =
                await consultingPlansRepository.GetAsync(x => x.Id == userMedicalInfo.ConsultingPlansId,
                    cancellationToken);

            consultingPlans.VideoCall = medicalInfoAddDto.ConsultingPlans.VoiceCalls;
            consultingPlans.VoiceCalls = medicalInfoAddDto.ConsultingPlans.VideoCall;
            consultingPlans.SMSConversation = medicalInfoAddDto.ConsultingPlans.SMSConversation;

            await consultingPlansRepository.UpdateAsync(consultingPlans, cancellationToken);

            userMedicalInfo.Biography = medicalInfoAddDto.Biography;
            userMedicalInfo.CityId = medicalInfoAddDto.CityId;
            userMedicalInfo.ClinicAddress = medicalInfoAddDto.ClinicAddress;
            userMedicalInfo.ClinicPhoneNumber = medicalInfoAddDto.ClinicPhoneNumber;
            userMedicalInfo.ConsultingPlansId = consultingPlans.Id;
            userMedicalInfo.ImageCilinic = medicalInfoAddDto.ImageCilinic;
            userMedicalInfo.Instagram = medicalInfoAddDto.Instagram;
            userMedicalInfo.MedicalSystemCode = medicalInfoAddDto.MedicalSystemCode;
            userMedicalInfo.SpecialityId = medicalInfoAddDto.SpecialityId;
            userMedicalInfo.SpecialityTypeId = medicalInfoAddDto.SpecialTypeId;
            userMedicalInfo.ProvinceId = medicalInfoAddDto.ProvinceId;

            await medicalInfoRepository.UpdateAsync(userMedicalInfo, cancellationToken);
        }


        var medicalInfoDto = userMedicalInfo.Adapt<MedicalInfoDto>();

        return new SuccessDataResult<MedicalInfoDto>(medicalInfoDto);
    }

    public async Task<DataResult<MedicalInfoDto>> GetMedicalInfoById(CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var userMedicalInfo = await (
            from medicalInfo in medicalInfoRepository.TableNoTracking
            join consultingPlans in consultingPlansRepository.TableNoTracking on medicalInfo.ConsultingPlansId equals
                consultingPlans.Id
            join city in cityRepository.TableNoTracking on medicalInfo.CityId equals city.Id
            join province in provinceRepository.TableNoTracking on medicalInfo.ProvinceId equals province.Id
            join speciality in specialtiesRepository.TableNoTracking on medicalInfo.SpecialityId equals speciality.Id
            join specialityType in specialityTypeRepository.TableNoTracking on medicalInfo.SpecialityTypeId equals
                specialityType.Id
            where
                medicalInfo.IsDeleted == false &&
                consultingPlans.IsDeleted == false &&
                city.IsDeleted == false &&
                province.IsDeleted == false &&
                speciality.IsDeleted == false &&
                specialityType.IsDeleted == false &&
                medicalInfo.UserId == currentUser.UserId
            select new MedicalInfoDto
            {
                Biography = medicalInfo.Biography,
                City = city.CityName,
                ClinicAddress = medicalInfo.ClinicAddress,
                ClinicPhoneNumber = medicalInfo.ClinicPhoneNumber,
                ConsultingPlans = new ConsultingPlansDto
                {
                    Id = consultingPlans.Id,
                    VideoCall = consultingPlans.VideoCall,
                    VoiceCalls = consultingPlans.VoiceCalls,
                    SMSConversation = consultingPlans.SMSConversation
                },
                ImageCilinic = medicalInfo.ImageCilinic,
                Instagram = medicalInfo.Instagram,
                MedicalSystemCode = medicalInfo.MedicalSystemCode,
                Speciality = speciality.Title,
                SpecialityType = specialityType.Title,
                Province = province.ProvinceName,
            }
        ).FirstOrDefaultAsync(cancellationToken);

        if (userMedicalInfo == null)
        {
            return new ErrorDataResult<MedicalInfoDto>(Messages.NotFound);
        }

        return new SuccessDataResult<MedicalInfoDto>(userMedicalInfo);
    }
}