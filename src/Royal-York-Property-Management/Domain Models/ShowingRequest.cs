using System;

namespace Domain_Models;

public partial class ShowingRequest
{
    public int Id { get; set; }

    public int PropertyId { get; set; }

    public string VisitorName { get; set; } = null!;

    public string VisitorEmail { get; set; } = null!;

    public string VisitorPhone { get; set; } = null!;

    public DateTime PreferredDate { get; set; }

    public string PreferredTime { get; set; } = null!;

    public string Notes { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending";

    public DateTime RequestedOn { get; set; } = DateTime.UtcNow;

    public virtual Property Property { get; set; } = null!;
}
