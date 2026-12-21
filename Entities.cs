using System;

namespace ShebaHub.Models
{
    public abstract class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Area { get; set; }
        public string UserType { get; protected set; }
        public string Status { get; set; }
        public abstract string GetDashboardTitle();
    }
    public class SuperAdminUser : User
    {
        public SuperAdminUser() { UserType = "SuperAdmin"; }
        public override string GetDashboardTitle() => "Super Admin — Platform Owner Control Center";
    }
    public class AdminUser : User
    {
        public int ProviderId { get; set; }
        public string BusinessName { get; set; }
        public string ProviderStatus { get; set; }

        public AdminUser() { UserType = "Admin"; }
        public override string GetDashboardTitle() => $"Provider Portal — {BusinessName}";
    }
    public class CustomerUser : User
    {
        public CustomerUser() { UserType = "Customer"; }
        public override string GetDashboardTitle() => $"Welcome to ShebaHub, {FullName}";
    }

    public class ServiceItem
    {
        public int ServiceId { get; set; }
        public int ProviderId { get; set; }
        public int CategoryId { get; set; }
        public string ServiceTitle { get; set; }
        public decimal BasePrice { get; set; }
        public int DailySlots { get; set; }
        public int MinSlotsAlert { get; set; }
        public string Description { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class OpenJob
    {
        public int JobId { get; set; }
        public int CustomerId { get; set; }
        public int CategoryId { get; set; }
        public string JobTitle { get; set; }
        public string JobDescription { get; set; }
        public string ServiceArea { get; set; }
        public decimal BudgetMin { get; set; }
        public decimal BudgetMax { get; set; }
        public DateTime PreferredDate { get; set; }
        public string Status { get; set; }
    }
}
