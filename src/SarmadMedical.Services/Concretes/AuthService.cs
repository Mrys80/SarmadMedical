using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SarmadMedical.Common.Abstracts;
using SarmadMedical.Common.Entities.Dto;
using SarmadMedical.Common.Entities.Entities;
using SarmadMedical.Common.Utilities.Constants;
using SarmadMedical.Common.Utilities.Enums;
using SarmadMedical.Common.Utilities.Results;
using SarmadMedical.Common.Utilities.Security.Hashing;
using SarmadMedical.Common.Utilities.Security.Jwt;
using SarmadMedical.Data.Abstracts;
using SarmadMedical.Entities.Dto;
using SarmadMedical.Entities.Dto.Auth;
using SarmadMedical.Entities.Dto.MediaPayamak;
using SarmadMedical.Entities.Dto.Session;
using SarmadMedical.Entities.Entities;
using SarmadMedical.Entities.Enums;
using SarmadMedical.Services.Abstracts;

namespace SarmadMedical.Services.Concretes;

public class AuthService : IAuthService, IScopedDependency
{
    private readonly IRepository<User> _userRepository;
    private readonly ITokenHelper _tokenHelper;
    private readonly ISessionService _sessionService;
    private readonly IRepository<Session> _sessionRepository;
    private readonly IRepository<Role> _roleRepository;
    private readonly IRepository<UsersSmsAuth> _userSmsAuthRepository;
    private readonly IRepository<UserRole> _userRoleRepository;


    public AuthService(IRepository<User> userRepository, ITokenHelper tokenHelper,
        ISessionService sessionService, IRepository<Session> sessionRepository, IRepository<Role> roleRepository, IRepository<UsersSmsAuth> userSmsAuthRepository, IRepository<UserRole> userRoleRepository)
    {
        _userRepository = userRepository;
        _tokenHelper = tokenHelper;
        _sessionService = sessionService;
        _sessionRepository = sessionRepository;
        _roleRepository = roleRepository;
        _userSmsAuthRepository = userSmsAuthRepository;
        _userRoleRepository = userRoleRepository;
    }


    public async Task<IDataResult<LoginResultDto>> OtpLogin(OtpDto otpDto, CancellationToken cancellationToken)
    {
        var user = await _userRepository.TableNoTracking.FirstOrDefaultAsync(user =>
            user.PhoneNumber == otpDto.PhoneNumber, cancellationToken: cancellationToken);

        if (user is null)
            return new ErrorDataResult<LoginResultDto>(Messages.UserNotFound);

        var userCode =
            await _userSmsAuthRepository.GetAsync(
                x => x.UserId == user.Id && !x.IsDeleted,
                cancellationToken);

        if (userCode.SmsCode != otpDto.Code)
        {
            return new ErrorDataResult<LoginResultDto>(Messages.AuthCodeWrong);
        }

        user.IsDeleted = false;
        await _userRepository.UpdateAsync(user, cancellationToken);
        userCode.IsDeleted = true;
        await _userSmsAuthRepository.UpdateAsync(userCode, cancellationToken);

        var roles = await GetUserRoles(user.Id, cancellationToken);

        var sessionAddDto = new SessionAddDto
        {
            RegUserId = user.Id
        };
        var session = await _sessionService.Add(sessionAddDto, cancellationToken);

        if (session.IsSuccess is false)
        {
            return new ErrorDataResult<LoginResultDto>(Messages.ServerError);
        }
        
        
        var accessToken = _tokenHelper.CreateToken(user, roles, session.Data.Id.ToString());


        var loginResultDto = new LoginResultDto
        {
            UserId = user.Id,
            Token = accessToken.Token,
            FirstName = user.FirstName,
            LastName = user.LastName,
            roles = roles
        };


        return new SuccessDataResult<LoginResultDto>(loginResultDto);
    }

    public async Task<IResult> UserSignUp(string phoneNumber, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetAsync(
            x => x.PhoneNumber == phoneNumber,
            cancellationToken);


        if (user == null)
        {
            user = await AddUser(phoneNumber, cancellationToken);
        }


        var smsData = await _userSmsAuthRepository
            .GetAsync(x => x.UserId == user.Id && x.IsDeleted == false, cancellationToken);


        if (smsData is null)
        {
            await SendSms(user, cancellationToken);
        }
        else if ((DateTime.Now - smsData.RegDate).TotalMinutes > 2)
        {
            smsData.IsDeleted = true;
            await SendSms(user, cancellationToken);
        }
        else
        {
            return new ErrorResult(Messages.WaitUntilSmsSend);
        }


        return new SuccessResult();
    }



    public async Task<IResult> Logout(CurrentUserDto currentUser, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetAsync(x =>
            x.Id == currentUser.UserId && x.IsDeleted == false, cancellationToken);

        if (user == null)
        {
            return new ErrorResult(Messages.UserNotFound);
        }

        var session =
            await _sessionRepository.GetAsync(x => x.Id == Guid.Parse(currentUser.SessionId), cancellationToken);

        if (session != null)
        {
            session.IsDeleted = true;
            await _sessionRepository.UpdateAsync(session, cancellationToken);
        }

        return new SuccessResult();
    }

    
    private async Task<List<RoleDto>> GetUserRoles(int userId, CancellationToken cancellationToken)
    {
        var data = await (from userRole in _userRoleRepository.Table
                join role in _roleRepository.Table on userRole.RoleId equals role.Id
                where userRole.UserId == userId && userRole.IsDeleted == false
                select new RoleDto { Id = role.Id, Title = role.Title })
            .ToListAsync(cancellationToken);

        return [..data];
    }
    
    
        private async Task SendSms(User user,
        CancellationToken cancellationToken)
    {
        var authDigit = GenerateRandomNo().ToString();

        var message =
            SMSConstant.Title +
            Environment.NewLine +
            SMSConstant.SubmitCode +
            Environment.NewLine +
            authDigit;

        var values = new Dictionary<string, string>
        {
            { "userName", "mt.09142195677" },
            { "password", "evm*137" },
            { "fromNumber", "1000101" },
            { "toNumbers", user.PhoneNumber },
            { "messageContent", message },
            { "isFlash", "False" },
        };

        var content = new FormUrlEncodedContent(values);
        var response = await new HttpClient().PostAsync($"http://{SMSConstant.SMSUrl}/api/v1/RestWebApi/SendBatchSms",
            content,
            cancellationToken);
        var responseString = await response.Content.ReadAsStringAsync(cancellationToken);


        var mediaPayamakDto = JsonConvert.DeserializeObject<MediaPayamakDto>(responseString);

        await AddSmsToRepository(user, authDigit, cancellationToken);
    }


    private static int GenerateRandomNo()
    {
        const int min = 1000;
        const int max = 9999;
        var rdm = new Random();
        return rdm.Next(min, max);
    }

    private async Task AddSmsToRepository(User user, string authDigit,
        CancellationToken cancellationToken)
    {
        var userSmsAuth = new UsersSmsAuth
        {
            UserId = user.Id,
            SmsCode = authDigit,
            RegUserId = 0,
            RegDate = DateTime.Now,
            IsDeleted = false
        };
        await _userSmsAuthRepository.AddAsync(userSmsAuth, cancellationToken);
    }


    private async Task<User> AddUser(string phoneNumber,
        CancellationToken cancellationToken)
    {
        var user = new User
        {
            PhoneNumber = phoneNumber,
            IsDeleted = true,
            RegDate = DateTime.Now,
            RegUserId = 0
        };
        await _userRepository.AddAsync(user, cancellationToken);


        var role = new UserRole
        {
            RoleId = (int)Roles.User,
            UserId = user.Id,
            RegDate = DateTime.Now,
            IsDeleted = false,
            RegUserId = user.Id
        };

        await _userRoleRepository.AddAsync(role, cancellationToken);

        return user;
    }


}