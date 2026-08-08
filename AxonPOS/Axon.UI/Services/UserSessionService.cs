using Axon.Application.DTOs.Authentication;
using Axon.Domain.Entities;

namespace Axon.UI.Services
{
    public static class UserSessionService
    {
        public static int CurrentUserId { get; set; } = 1;
        public static string CurrentUsername { get; set; } = "admin";
        public static int CurrentRoleId { get; set; } = 1; // 1 = Admin, 2 = Cashier

        public static bool IsAdmin => CurrentRoleId == 1;
        public static bool IsCashier => CurrentRoleId == 2;

        public static string RoleName => CurrentRoleId switch
        {
            1 => "المدير العام",
            2 => "كاشير المبيعات",
            _ => "مستخدم"
        };

        public static void SetSession(LoginResponseDto response)
        {
            CurrentUserId = response.UserId;
            CurrentUsername = response.Username;
            CurrentRoleId = response.RoleId;
        }

        public static void ClearSession()
        {
            CurrentUserId = 0;
            CurrentUsername = string.Empty;
            CurrentRoleId = 0;
        }
    }
}
