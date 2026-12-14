using OculusStudios.Platform.Core;

namespace CustomCampaigns.Managers
{
    public class UserInfoManager
    {
        IPlatform _platform;

        private static UserInfoManager _instance;
        private UserInfo _userInfo;

        public static UserInfo UserInfo
        {
            get
            {
                if (_instance._userInfo == null)
                {
                    _instance.GetUserInfo();
                }

                return _instance._userInfo ?? new UserInfo(UserInfo.Platform.Test, "", "");
            }
        }

        public UserInfoManager(IPlatform platform)
        {
            _platform = platform;
            _instance = this;
            GetUserInfo();
        }

        public void GetUserInfo()
        {
            var user = _platform.user;
            if (user == null)
            {
                return;
            }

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

            _userInfo = new UserInfo(platform, user.userId.ToString(), user.displayName);
        }
    }
}
