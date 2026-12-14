using System;

namespace Domain_Models;

public partial class MaintenanceTicket
{
    public int Id { get; set; }

    public string TicketCode { get; set; } = null!;

    public int PropertyId { get; set; }

    public string RequesterName { get; set; } = null!;

    public string RequesterEmail { get; set; } = null!;

    public string IssueType { get; set; } = null!;

    public string Description { get; set; } = string.Empty;

    public string Priority { get; set; } = "Medium";

    public string Status { get; set; } = "Open";

    public string AssignedTo { get; set; } = "Unassigned";

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedOn { get; set; }

    public virtual Property Property { get; set; } = null!;
}
