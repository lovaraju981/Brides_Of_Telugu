using Brides_Of_Telugu.Requests;
using Brides_Of_Telugu.Responses;

namespace Brides_Of_Telugu.Services.IServices
{
    public interface IEnquiryFormServices
    {
        Task<CreateEnquiryResponse> CreateEnquiry(CreateEnquiryRequest request);
        Task<CreateInItResponse> GetInitDataAsync();
        Task<List<EnquiryListResponse>> GetAllEnquiries();
    }
}
