using System;
using System.Collections.Generic;

namespace Brides_Of_Telugu.Models;

public partial class Service
{
    public int Id { get; set; }

    public string ServiceName { get; set; } = null!;

    public bool? IsActive { get; set; }

    public bool? IsTrash { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<EnquiryService> EnquiryServices { get; set; } = new List<EnquiryService>();
}
