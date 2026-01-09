using Brides_Of_Telugu.Models;

namespace Brides_Of_Telugu.Repositorys.IRepositorys
{
    public interface IEnquiryRespository
    {
        Task CreateEnquiry(Enquiry enquiry);
        Task<List<Category>> GetCategoriesAsync();
        Task<List<Location>> GetLocationsAsync();
        Task<List<Service>> GetServicesAsync();
        Task<List<Enquiry>> GetAllEnquiriesAsync();
    }
}
