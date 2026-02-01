using SMARTPOS.Models;

namespace SMARTPOS.Services
{
    public static class SessionService
    {
        public static User? CurrentUser { get; set; }

        public static bool IsAdmin => CurrentUser?.Role == UserRole.Admin;
        public static bool IsCashier => CurrentUser?.Role == UserRole.Cashier;
        public static bool IsAuthenticated => CurrentUser != null;

        public static void Logout()
        {
            CurrentUser = null;
        }

        public static bool HasPermission(Permission permission)
        {
            if (CurrentUser == null) return false;

            return permission switch
            {
                Permission.ViewDashboard => true, // Both can view
                Permission.ManageProducts => IsAdmin,
                Permission.ManageSales => true, // Both can manage sales
                Permission.ViewReports => true, // Both can view reports
                Permission.ManageUsers => IsAdmin,
                Permission.ManageSettings => IsAdmin,
                Permission.ManageStock => IsAdmin,
                _ => false
            };
        }
    }

    public enum Permission
    {
        ViewDashboard,
        ManageProducts,
        ManageSales,
        ViewReports,
        ManageUsers,
        ManageSettings,
        ManageStock
    }
}
