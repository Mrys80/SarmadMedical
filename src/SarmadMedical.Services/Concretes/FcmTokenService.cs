using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Entities.Entities;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Common.Utilities.Settings;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class FcmTokenService : IFcmTokenService, IScopedDependency
{
    private readonly IRepository<User> _userRepository;
    private readonly FcmSetting _fcmSetting;


    public FcmTokenService(IOptions<Setting> setting, IRepository<User> userRepository)
    {
        _userRepository = userRepository;
        _fcmSetting = setting.Value.FcmSetting;
    }

    public string Encrypt(string plainText)
    {
        var encryptionKey = _fcmSetting.Key;
        var encryptedText = "";

        try
        {
            using Aes aesAlg = Aes.Create();
            aesAlg.Key = Encoding.UTF8.GetBytes(encryptionKey);
            aesAlg.IV = new byte[16]; // Initialization vector; should be unique and random for each encryption

            var encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

            using var msEncrypt = new MemoryStream();
            using var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write);
            using var swEncrypt = new StreamWriter(csEncrypt);
            swEncrypt.Write(plainText);
            encryptedText = Convert.ToBase64String(msEncrypt.ToArray());
        }
        catch (Exception ex)
        {
            // Handle exceptions, log, or throw further
            throw new Exception("Encryption failed.", ex);
        }

        return encryptedText;
    }

    public string Decrypt(string encryptedText)
    {
        var encryptionKey = _fcmSetting.Key;
        var keyBytes = Encoding.UTF8.GetBytes(encryptionKey);
        var encryptedBytes = Convert.FromBase64String(encryptedText);

        using var aesAlg = Aes.Create();
        aesAlg.Key = keyBytes;
        aesAlg.IV = new byte[16]; // Initialization vector; should be the same as used for encryption

        var decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

        using var msDecrypt = new MemoryStream(encryptedBytes);
        using var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
        using var srDecrypt = new StreamReader(csDecrypt);
        return srDecrypt.ReadToEnd();
    }

    public async Task<IResult> UpdateFcmToken(string token, CurrentUserDto currentUser,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetAsync(user => user.Id == currentUser.UserId, cancellationToken);

        user.FcmToken = Encrypt(token);

        await _userRepository.UpdateAsync(user, cancellationToken);

        return new SuccessResult(Messages.SuccessfullyDone);
    }
}