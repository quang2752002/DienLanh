using Dms.Domain.Interfaces;

namespace Dms.Domain.Common
{
    public static class SystemSettingKeys
    {
        public const string CompanyName = "CompanyName";
        public const string Address = "Address";
        public const string Hotline = "Hotline";
        public const string Email = "Email";
        public const string SmtpHost = "SmtpHost";
        public const string SmtpPort = "SmtpPort";
        public const string SmtpEnableSsl = "SmtpEnableSsl";
        public const string SmtpFrom = "SmtpFrom";
        public const string SmtpUsername = "SmtpUsername";
        public const string SmtpPassword = "SmtpPassword";
        public const string WorkingHours = "WorkingHours";
        public const string Zalo = "Zalo";
        
        // Backward compatibility
        public const string PhoneNumber = "ContactPhoneNumber";
    }

    public static class AppConstants
    {
        public static class Roles
        {
            public const string Admin = "Admin";
            public const string User = "User";
        }

        public static class Pagination
        {
            public const int DefaultPageIndex = 1;
            public const int DefaultPageSize = 10;
            public const int MaxPageSize = 100;
        }

        public static class System
        {
            public const string DefaultCreatedBy = "System";
        }

        public static class SystemSettingKeys
        {
            public const string CompanyName = Common.SystemSettingKeys.CompanyName;
            public const string Address = Common.SystemSettingKeys.Address;
            public const string Hotline = Common.SystemSettingKeys.Hotline;
            public const string Email = Common.SystemSettingKeys.Email;
            public const string SmtpHost = Common.SystemSettingKeys.SmtpHost;
            public const string SmtpPort = Common.SystemSettingKeys.SmtpPort;
            public const string SmtpEnableSsl = Common.SystemSettingKeys.SmtpEnableSsl;
            public const string SmtpFrom = Common.SystemSettingKeys.SmtpFrom;
            public const string SmtpUsername = Common.SystemSettingKeys.SmtpUsername;
            public const string SmtpPassword = Common.SystemSettingKeys.SmtpPassword;
            public const string WorkingHours = Common.SystemSettingKeys.WorkingHours;
            public const string PhoneNumber = Common.SystemSettingKeys.PhoneNumber;
            public const string Zalo = Common.SystemSettingKeys.Zalo;
        }
    }
}
