using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Address;

namespace SarmadMedical.Services.Abstracts;

public interface IAddressService
{
    Task<DataResult<AddressDto>> AddAddress(AddressAddDto addressAddDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken);

    Task<DataResult<AddressDto>> UpdateAddress(AddressUpdateDto addressUpdateDto, CurrentUserDto currentUser,
        CancellationToken cancellationToken);

    Task<DataResult<AddressDto>> GetAddressById(int id, CancellationToken cancellationToken);

    Task<ListResult<List<AddressDto>>> GetAllAddress(CancellationToken cancellationToken);

    Task<Result> DeleteHealthBank(int id ,CurrentUserDto currentUser, CancellationToken cancellationToken);
}