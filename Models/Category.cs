using System;
using System.Collections.Generic;

namespace Brides_Of_Telugu.Models;

public partial class Category
{
    public int Id { get; set; }

    public string CategoryName { get; set; } = null!;

    public bool? IsActive { get; set; }

    public bool? IsTrash { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Enquiry> Enquiries { get; set; } = new List<Enquiry>();
}
