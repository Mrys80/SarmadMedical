using Microsoft.AspNetCore.Http;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Entities.Dto.Image;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class FileService : IFileService, IScopedDependency
{
    private const string Path = @"/home/temp";


    public async Task<DataResult<ImageDto>> DownloadFile(string imageId, CancellationToken cancellationToken)
    {
        var filePath = $"{Path}/{imageId}";
        if (!File.Exists(filePath))
        {
            return new ErrorDataResult<ImageDto>(Messages.NotFound);
        }

        var fileBytes = await File.ReadAllBytesAsync(filePath, cancellationToken);
        var imageDto = new ImageDto
        {
            Image = fileBytes
        };
        return new SuccessDataResult<ImageDto>(imageDto);
    }

    public async Task<DataResult<UploadDto>> UploadFile(IFormFile file, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(Path))
        {
            Directory.CreateDirectory(Path);
        }

        var guid = Guid.NewGuid().ToString().Replace("-", "");
        var extension = System.IO.Path.GetExtension(file.FileName);
        var fileName = $"{guid}{extension}";
        var filePath = System.IO.Path.Combine(Path, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream, cancellationToken);

        var uploadDto = new UploadDto()
        {
            ImageId = fileName
        };

        return new SuccessDataResult<UploadDto>(uploadDto);
    }
}