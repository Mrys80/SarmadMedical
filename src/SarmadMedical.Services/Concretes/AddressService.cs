using Mapster;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Address;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class AddressService(IRepository<Address> addressRepository) : IAddressService, IScopedDependency
{
    public async Task<DataResult<AddressDto>> AddAddress(AddressAddDto addressAddDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var address = new Address
        {
            Text = addressAddDto.Text,
            latitude = addressAddDto.latitude,
            Longitude = addressAddDto.Longitude,
            PostalCode = addressAddDto.PostalCode,
            RegDate = DateTime.Now,
            RegUserId = currentUser.UserId,
            IsDeleted = false
        };

        await addressRepository.AddAsync(address, cancellationToken);

        var addressDto = address.Adapt<AddressDto>();

        return new SuccessDataResult<AddressDto>(addressDto);
    }

    public async Task<DataResult<AddressDto>> UpdateAddress(AddressUpdateDto addressUpdateDto,
        CurrentUserDto currentUser, CancellationToken cancellationToken)
    {
        var address = await addressRepository.GetAsync(
            a =>
                a.Id == addressUpdateDto.Id &&
                a.IsDeleted == false,
            cancellationToken);

        address.Id = addressUpdateDto.Id;
        address.latitude = addressUpdateDto.latitude;
        address.Longitude = addressUpdateDto.Longitude;
        address.Text = addressUpdateDto.Text;
        address.PostalCode = addressUpdateDto.PostalCode;
        address.UserId = addressUpdateDto.UserId;

        await addressRepository.UpdateAsync(address, cancellationToken);

        var addressDto = address.Adapt<AddressDto>();

        return new SuccessDataResult<AddressDto>(addressDto);
    }

    public async Task<DataResult<AddressDto>> GetAddressById(int id, CancellationToken cancellationToken)
    {
        var address = await addressRepository.GetAsync(
            a =>
                a.Id == id &&
                a.IsDeleted == false,
            cancellationToken
        );

        await addressRepository.UpdateAsync(address, cancellationToken);

        var addressDto = address.Adapt<AddressDto>();

        return new SuccessDataResult<AddressDto>(addressDto);
    }

    public async Task<ListResult<List<AddressDto>>> GetAllAddress(CancellationToken cancellationToken)
    {
        var address = await addressRepository.GetListAsync(
            a =>
                a.IsDeleted == false, cancellationToken: cancellationToken);

        var addressDtos = address.Adapt<List<AddressDto>>();

        return new SuccessListResult<List<AddressDto>>(addressDtos);
    }

    public async Task<Result> DeleteHealthBank(int id,CurrentUserDto currentUser ,CancellationToken cancellationToken)
    {
        var address = await addressRepository.GetAsync(
            d =>
                d.Id == id &&
                d.IsDeleted == false,
            cancellationToken);

        address.IsDeleted = true;

        await addressRepository.UpdateAsync(address, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }
}