namespace Brides_Of_Telugu.Requests
{
    public class CreateEnquiryRequest
    {
            public int Id { get; set; }
            public string Name { get; set; } 
            public string MobileNo { get; set; }
            public int? LocationId { get; set; }
            public int? CategoryId { get; set; }
            public DateOnly? EventDate { get; set; }
            public DateOnly? CallbackDate { get; set; }
            public TimeSpan? CallbackTime { get; set; }
            public string? Comments { get; set; }
            public decimal BudgetMin { get; set; }
            public decimal BudgetMax { get; set; }
            public List<int> ServiceIds { get; set; } = new();
       
    }
}
