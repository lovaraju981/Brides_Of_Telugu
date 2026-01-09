namespace Brides_Of_Telugu.Responses
{
    public class CreateEnquiryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string MobileNo { get; set; } = null!;
        public int? LocationId { get; set; }
        public int? CategoryId { get; set; }
        public List<int> ServiceIds { get; set; } = new();
    }
}
