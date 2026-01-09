using Brides_Of_Telugu.Models;

namespace Brides_Of_Telugu.DTOs
{
    public class EnquiryServiceDTO
    {
        public int Id { get; set; }
        public int EnquiryId { get; set; }
        public int ServiceId { get; set; }
        public bool IsTrash { get; set; }

        public Enquiry Enquiry { get; set; } = null!;
    }
}
