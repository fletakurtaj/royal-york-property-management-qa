using System;

namespace Domain_Models;

public partial class PaymentRecord
{
    public int Id { get; set; }

    public int PropertyId { get; set; }

    public string TenantName { get; set; } = null!;

    public decimal Amount { get; set; }

    public string Method { get; set; } = null!;

    public string Status { get; set; } = "Pending";

    public DateTime DueDate { get; set; }

    public DateTime? PaidOn { get; set; }

    public virtual Property Property { get; set; } = null!;
}
