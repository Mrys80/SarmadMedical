using Microsoft.AspNetCore.Http;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto.Image;

namespace SarmadMedical.Services.Abstracts;

public interface IFileService
{
    Task<DataResult<ImageDto>> DownloadFile(string imageId, CancellationToken cancellationToken);
    Task<DataResult<UploadDto>> UploadFile(IFormFile file, CancellationToken cancellationToken);
}