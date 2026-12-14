using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InfraStructure.ViewModels
{
    public class OperationsDashboardVm
    {
        public string CompanyName { get; set; } = "Royal York Property Management";
        public int ActiveAssets { get; set; }
        public int OccupiedAssets { get; set; }
        public int OpenMaintenanceTickets { get; set; }
        public int PendingPayments { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public List<RoleCardVm> Roles { get; set; } = new();
        public List<DocumentAssetVm> Documents { get; set; } = new();
        public List<LeaseWorkflowVm> LeaseWorkflows { get; set; } = new();
        public List<MaintenanceTicketVm> MaintenanceTickets { get; set; } = new();
        public List<PaymentRecordVm> Payments { get; set; } = new();
        public List<AnalyticsMetricVm> Analytics { get; set; } = new();
        public List<ShowingRequestVm> Showings { get; set; } = new();
        public List<AgreementVm> Agreements { get; set; } = new();
    }

    public class RoleCardVm
    {
        public string RoleName { get; set; } = string.Empty;
        public string Responsibility { get; set; } = string.Empty;
        public string AccessLevel { get; set; } = string.Empty;
    }

    public class DocumentAssetVm
    {
        public string PropertyName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class LeaseWorkflowVm
    {
        public string ApplicantName { get; set; } = string.Empty;
        public string PropertyName { get; set; } = string.Empty;
        public string CurrentStep { get; set; } = string.Empty;
        public string NextAction { get; set; } = string.Empty;
    }

    public class MaintenanceTicketVm
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public string TicketCode { get; set; } = string.Empty;
        public string PropertyName { get; set; } = string.Empty;
        public string RequesterName { get; set; } = string.Empty;
        public string RequesterEmail { get; set; } = string.Empty;
        public string IssueType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string AssignedTo { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }

    public class PaymentRecordVm
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public string PropertyName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Method { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        public DateTime? PaidOn { get; set; }
    }

    public class AnalyticsMetricVm
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Detail { get; set; } = string.Empty;
    }

    public class ShowingRequestVm
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; } = string.Empty;

        [Required]
        public string VisitorName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string VisitorEmail { get; set; } = string.Empty;

        [Required]
        public string VisitorPhone { get; set; } = string.Empty;

        [Required]
        public DateTime PreferredDate { get; set; }

        [Required]
        public string PreferredTime { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime RequestedOn { get; set; } = DateTime.UtcNow;
    }

    public class MaintenanceTicketCreateVm
    {
        public int Id { get; set; }
        public string TicketCode { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Property is required")]
        public int PropertyId { get; set; }

        [Required]
        public string RequesterName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string RequesterEmail { get; set; } = string.Empty;

        [Required]
        public string IssueType { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Priority { get; set; } = "Medium";

        [Required]
        public string Status { get; set; } = "Open";

        public string AssignedTo { get; set; } = string.Empty;
    }

    public class PropertyOptionVm
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
    }

    public class AgreementVm
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public string AgreementCode { get; set; } = string.Empty;
        public string PropertyTitle { get; set; } = string.Empty;
        public string TenantName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal MonthlyRent { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class LeaseAgreementCreateVm
    {
        public int Id { get; set; }
        public string AgreementCode { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Property is required")]
        public int PropertyId { get; set; }

        [Required]
        public string TenantName { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public decimal MonthlyRent { get; set; }

        [Required]
        public string Status { get; set; } = "Draft";
    }

    public class PaymentRecordCreateVm
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Property is required")]
        public int PropertyId { get; set; }

        [Required]
        public string TenantName { get; set; } = string.Empty;

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string Method { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Pending";

        [Required]
        public DateTime DueDate { get; set; }

        public DateTime? PaidOn { get; set; }
    }
}
