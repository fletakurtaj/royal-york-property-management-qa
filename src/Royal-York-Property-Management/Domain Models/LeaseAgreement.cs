using System;

namespace Domain_Models;

public partial class LeaseAgreement
{
    public int Id { get; set; }

    public string AgreementCode { get; set; } = null!;

    public int PropertyId { get; set; }

    public string TenantName { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public decimal MonthlyRent { get; set; }

    public string Status { get; set; } = "Draft";

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    public virtual Property Property { get; set; } = null!;
}
