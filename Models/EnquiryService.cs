using System;
using System.Collections.Generic;

namespace Brides_Of_Telugu.Models;

public partial class EnquiryService
{
    public int Id { get; set; }

    public int EnquiryId { get; set; }

    public int ServiceId { get; set; }

    public bool? IsTrash { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Enquiry Enquiry { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;
}
