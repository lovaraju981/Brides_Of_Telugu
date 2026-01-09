namespace Brides_Of_Telugu.Responses
{
    public class EnquiryListResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string? LocationName { get; set; }
        public string? CategoryName { get; set; }
        public DateOnly? EventDate { get; set; }
        public decimal? BudgetMin { get; set; }
        public decimal? BudgetMax { get; set; }
        public List<string> Services { get; set; } = new();
    }
}
