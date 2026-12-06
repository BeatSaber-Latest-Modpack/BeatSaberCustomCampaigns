using OculusStudios.Platform.Core;

namespace CustomCampaigns.Managers
{
    public class UserInfoManager
    {
        IPlatform _platform;

        public static UserInfo UserInfo;

        public UserInfoManager(IPlatform platform)
        {
            _platform = platform;
            GetUserInfo();
        }

        public void GetUserInfo()
        {
            // taken from NetworkPlayerModel<T>.InitAuthenticationTokenProvider()
            UserInfo.Platform platform;
            switch (_platform.key)
            {
                case "steam":
                    platform = UserInfo.Platform.Steam;
                    break;
                case "oculus":
                case "oculus-mock":
                    platform = UserInfo.Platform.Oculus;
                    break;
                default:
                    platform = UserInfo.Platform.Test;
                    break;
            }

            UserInfo = new UserInfo(platform, _platform.user.userId.ToString(), _platform.user.displayName);
        }
    }
}
