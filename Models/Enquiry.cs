using System;
using System.Collections.Generic;

namespace Brides_Of_Telugu.Models;

public partial class Enquiry
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string MobileNo { get; set; } = null!;

    public int? LocationId { get; set; }

    public int? CategoryId { get; set; }

    public DateOnly? EventDate { get; set; }

    public DateOnly? CallbackDate { get; set; }

    public TimeOnly? CallbackTime { get; set; }

    public string? Comments { get; set; }

    public decimal? BudgetMin { get; set; }

    public decimal? BudgetMax { get; set; }

    public bool? IsTrash { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<EnquiryService> EnquiryServices { get; set; } = new List<EnquiryService>();

    public virtual Location? Location { get; set; }
}
