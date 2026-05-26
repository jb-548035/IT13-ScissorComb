using System;
using System.Collections.Generic;

namespace ScissorCombApp.Models.ViewModels
{
    public class ChartData
    {
        public string Label { get; set; } = string.Empty;
        public double Value { get; set; }
    }

    public class ReportDataViewModel
    {
        public List<RevenueReportItem> RevenueReport { get; set; } = new();
        public List<CustomerRetentionReportItem> CustomerRetentionReport { get; set; } = new();
        public List<EmployeePerformanceReportItem> EmployeePerformanceReport { get; set; } = new();
        public List<ServicePopularityReportItem> ServicePopularityReport { get; set; } = new();
        public decimal TotalRevenue { get; set; }
    }

    public class RevenueReportItem
    {
        public DateTime Date { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string BarberName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class CustomerRetentionReportItem
    {
        public string CustomerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int TotalVisits { get; set; }
        public string LoyaltyLevel { get; set; } = string.Empty;
        public int LoyaltyPoints { get; set; }
        public DateTime? LastVisit { get; set; }
        public decimal TotalSpent { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class EmployeePerformanceReportItem
    {
        public string EmployeeName { get; set; } = string.Empty;
        public int TotalAppointments { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal CommissionEarned { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public double AvgRating { get; set; }
    }

    public class ServicePopularityReportItem
    {
        public string ServiceName { get; set; } = string.Empty;
        public int TimesBooked { get; set; }
        public decimal TotalRevenue { get; set; }
        public string Category { get; set; } = string.Empty;
    }
}