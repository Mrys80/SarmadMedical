using Mapster;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Disease;
using SarmadMedical.Entities.Dto.DrugAllergy;
using SarmadMedical.Entities.Dto.FoodAllergy;
using SarmadMedical.Entities.Dto.UserMedicalRecord;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class UserMedicalRecordService(
    IRepository<UserMedicalRecord> userMedicalRecordRepository,
    IRepository<FoodAllergy> foodAllergyRepository,
    IRepository<DrugAllergy> drugAllergyRepository,
    IRepository<Disease> diseaseRepository) : IUserMedicalRecordService, IScopedDependency
{
    public async Task<DataResult<UserMedicalRecordDto>> AddUserMedicalRecord(
        UserMedicalRecordAddDto userMedicalRecordAddDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var userMedicalRecord = new UserMedicalRecord
        {
            DiseaseId = userMedicalRecordAddDto.DiseaseId,
            DrugAllergyId = userMedicalRecordAddDto.DrugAllergyId,
            FoodAllergyId = userMedicalRecordAddDto.FoodAllergyId,
            UserId = userMedicalRecordAddDto.UserId,
            RegDate = DateTime.Now,
            RegUserId = currentUser.UserId,
            IsDeleted = false
        };

        await userMedicalRecordRepository.AddAsync(userMedicalRecord, cancellationToken);

        var userMedicalRecordDto = userMedicalRecord.Adapt<UserMedicalRecordDto>();

        return new SuccessDataResult<UserMedicalRecordDto>(userMedicalRecordDto);
    }

    public async Task<DataResult<UserMedicalRecordDto>> UpdateUserMedicalRecord(
        UserMedicalRecordUpdateDto userMedicalRecordUpdateDto,
        CancellationToken cancellationToken)
    {
        var userMedicalRecord = await userMedicalRecordRepository.GetAsync(
            hbm =>
                hbm.Id == userMedicalRecordUpdateDto.Id &&
                hbm.IsDeleted == false,
            cancellationToken
        );

        userMedicalRecord.DiseaseId = userMedicalRecordUpdateDto.DiseaseId;
        userMedicalRecord.DrugAllergyId = userMedicalRecordUpdateDto.DrugAllergyId;
        userMedicalRecord.FoodAllergyId = userMedicalRecordUpdateDto.FoodAllergyId;
        userMedicalRecord.UserId = userMedicalRecordUpdateDto.UserId;

        await userMedicalRecordRepository.UpdateAsync(userMedicalRecord, cancellationToken);

        var umrDto = userMedicalRecord.Adapt<UserMedicalRecordDto>();

        return new SuccessDataResult<UserMedicalRecordDto>(umrDto);
    }

    public async Task<DataResult<UserMedicalRecordDto>> GetUserMedicalRecords(CurrentUserDto currentUserDto,
        CancellationToken cancellationToken)
    {
        var userMedicalRecords = await userMedicalRecordRepository.GetAsync(
            umr => umr.UserId == currentUserDto.UserId && umr.IsDeleted == false,
            cancellationToken: cancellationToken);

        var foodAllergyIds = !string.IsNullOrEmpty(userMedicalRecords.FoodAllergyId)
            ? userMedicalRecords.FoodAllergyId.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse)
                .ToList()
            : new List<int>();

        var drugAllergyIds = !string.IsNullOrEmpty(userMedicalRecords.DrugAllergyId)
            ? userMedicalRecords.DrugAllergyId.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse)
                .ToList()
            : new List<int>();

        var diseaseIds = !string.IsNullOrEmpty(userMedicalRecords.DiseaseId)
            ? userMedicalRecords.DiseaseId.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse)
                .ToList()
            : new List<int>();

        var foodAllergies =
            await foodAllergyRepository.GetListAsync(fa => foodAllergyIds.Contains(fa.Id),
                cancellationToken: cancellationToken);

        var drugAllergies =
            await drugAllergyRepository.GetListAsync(da => drugAllergyIds.Contains(da.Id),
                cancellationToken: cancellationToken);

        var diseases =
            await diseaseRepository.GetListAsync(d => diseaseIds.Contains(d.Id), cancellationToken: cancellationToken);

        var faDtos = foodAllergies.Adapt<List<FoodAllergyDto>>();

        var daDtos = drugAllergies.Adapt<List<DrugAllergyDto>>();

        var dDtos = diseases.Adapt<List<DiseaseDto>>();

        var userMedicalRecordDto = new UserMedicalRecordDto
        {
            Id = userMedicalRecords.Id,
            UserId = userMedicalRecords.UserId,
            FoodAllergies = faDtos,
            DrugAllergies = daDtos,
            Diseasese = dDtos
        };

         return new SuccessDataResult<UserMedicalRecordDto>(userMedicalRecordDto);
    }

    public async Task<DataResult<UserMedicalRecordDto>> GetUserMedicalRecordByUserId(int id,
        CancellationToken cancellationToken)
    {
        var userMedicalRecord = await userMedicalRecordRepository.GetAsync(
            umr =>
                umr.Id == id &&
                umr.IsDeleted == false,
            cancellationToken);

        var foodAllergyIds = !string.IsNullOrEmpty(userMedicalRecord.FoodAllergyId)
            ? userMedicalRecord.FoodAllergyId.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse)
                .ToList()
            : new List<int>();

        var drugAllergyIds = !string.IsNullOrEmpty(userMedicalRecord.DrugAllergyId)
            ? userMedicalRecord.DrugAllergyId.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse)
                .ToList()
            : new List<int>();

        var diseaseIds = !string.IsNullOrEmpty(userMedicalRecord.DiseaseId)
            ? userMedicalRecord.DiseaseId.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList()
            : new List<int>();

        var foodAllergies = await foodAllergyRepository.GetListAsync(fa => foodAllergyIds.Contains(fa.Id),
            cancellationToken: cancellationToken);

        var drugAllergies = await drugAllergyRepository.GetListAsync(da => drugAllergyIds.Contains(da.Id),
            cancellationToken: cancellationToken);

        var diseases =
            await diseaseRepository.GetListAsync(d => diseaseIds.Contains(d.Id), cancellationToken: cancellationToken);

        var faDtos = foodAllergies.Adapt<List<FoodAllergyDto>>();

        var daDtos = drugAllergies.Adapt<List<DrugAllergyDto>>();

        var dDtos = diseases.Adapt<List<DiseaseDto>>();


        var userMedicalRecordDto = new UserMedicalRecordDto
        {
            Id = userMedicalRecord.Id,
            UserId = userMedicalRecord.UserId,
            FoodAllergies = faDtos,
            DrugAllergies = daDtos,
            Diseasese = dDtos
        };

        return new SuccessDataResult<UserMedicalRecordDto>(userMedicalRecordDto);
    }

    public async Task<Result> DeleteUserMedicalRecord(int id, CancellationToken cancellationToken)
    {
        var userMedicalRecord = await userMedicalRecordRepository.GetAsync(
            hbc =>
                hbc.Id == id &&
                hbc.IsDeleted == false,
            cancellationToken
        );

        userMedicalRecord.IsDeleted = true;

        await userMedicalRecordRepository.UpdateAsync(userMedicalRecord, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }
}