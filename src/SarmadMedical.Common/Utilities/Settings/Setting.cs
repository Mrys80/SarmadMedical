namespace SarmadMedical.Common.Utilities.Settings;

public class Setting
{
    public JwtSetting JwtSetting { get; set; }
    public PushEngineSetting PushEngineSetting { get; set; }
    public RedisSettings RedisSettings { get; set; }
    public FcmSetting FcmSetting { get; set; }
}