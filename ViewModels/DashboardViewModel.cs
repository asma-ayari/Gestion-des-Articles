using System.Collections.Generic;
using WebApplication2.Models;

namespace WebApplication2.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }

        public decimal MonthlyRevenue { get; set; }
        public int MonthlyOrders { get; set; }
        public int NewUsersThisMonth { get; set; }

        public List<TopProductViewModel> TopSellingProducts { get; set; } = new List<TopProductViewModel>();
        public List<Order> RecentOrders { get; set; } = new List<Order>();
        public List<SalesDataViewModel> SalesData { get; set; } = new List<SalesDataViewModel>();
        public List<UserRegistrationDataViewModel> UserRegistrationData { get; set; } = new List<UserRegistrationDataViewModel>();
    }

    public class TopProductViewModel
    {
        public string ProductName { get; set; }
        public int TotalSold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class SalesDataViewModel
    {
        public string Month { get; set; }
        public decimal Revenue { get; set; }
        public int Orders { get; set; }
    }

    public class UserRegistrationDataViewModel
    {
        public string Month { get; set; }
        public int NewUsers { get; set; }
    }
}