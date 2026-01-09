using Brides_Of_Telugu.DTOs;
using Brides_Of_Telugu.Models;
using Brides_Of_Telugu.Repositorys;
using Brides_Of_Telugu.Repositorys.IRepositorys;
using Brides_Of_Telugu.Requests;
using Brides_Of_Telugu.Responses;
using Brides_Of_Telugu.Services.IServices;

namespace Brides_Of_Telugu.Services
{
    public class EnquiryFormServices : IEnquiryFormServices
    {
        private readonly IEnquiryRespository _enquiryRespository;

        public EnquiryFormServices(IEnquiryRespository enquiryRespository)
        {
            _enquiryRespository = enquiryRespository;
        }
        public async Task<CreateEnquiryResponse> CreateEnquiry(CreateEnquiryRequest request)
        {
            var enquiry = new Enquiry
            {
                Name = request.Name,
                MobileNo = request.MobileNo,
                LocationId = request.LocationId,
                CategoryId = request.CategoryId,
                EventDate = request.EventDate,
                CallbackDate = request.CallbackDate,
                CallbackTime = request.CallbackTime.HasValue
                    ? TimeOnly.FromTimeSpan(request.CallbackTime.Value)
                    : null,
                Comments = request.Comments,
                BudgetMin = request.BudgetMin,
                BudgetMax = request.BudgetMax
            };

            // ✅ Add services BEFORE saving
            foreach (var serviceId in request.ServiceIds)
            {
                enquiry.EnquiryServices.Add(new EnquiryService
                {
                    ServiceId = serviceId
                });
            }

            // ✅ Save ONCE
            await _enquiryRespository.CreateEnquiry(enquiry);

            return new CreateEnquiryResponse
            {
                Id = enquiry.Id,
                Name = enquiry.Name,
                MobileNo = enquiry.MobileNo,
                LocationId = enquiry.LocationId,
                CategoryId = enquiry.CategoryId,
                ServiceIds = enquiry.EnquiryServices.Select(x => x.ServiceId).ToList()
            };
        }


        public async Task<CreateInItResponse> GetInitDataAsync()
        {
            var categories = await _enquiryRespository.GetCategoriesAsync();
            var locations = await _enquiryRespository.GetLocationsAsync();
            var services = await _enquiryRespository.GetServicesAsync();

            return new CreateInItResponse
            {
                Categories = categories.Select(x => new CommonResponseDTO
                {
                    Id = x.Id,
                    Name = x.CategoryName
                }).ToList(),

                Locations = locations.Select(x => new CommonResponseDTO
                {
                    Id = x.Id,
                    Name = x.CityName
                }).ToList(),

                Services = services.Select(x => new CommonResponseDTO
                {
                    Id = x.Id,
                    Name = x.ServiceName
                }).ToList()
            };
        }
        public async Task<List<EnquiryListResponse>> GetAllEnquiries()
        {
            var enquiries = await _enquiryRespository.GetAllEnquiriesAsync();

            if (enquiries == null || !enquiries.Any())
                return new List<EnquiryListResponse>();

            return enquiries.Select(e => new EnquiryListResponse
            {
                Id = e.Id,
                Name = e.Name ?? string.Empty,
                MobileNo = e.MobileNo ?? string.Empty,

                LocationName = e.Location?.CityName ?? string.Empty,
                CategoryName = e.Category?.CategoryName ?? string.Empty,

                EventDate = e.EventDate,
                BudgetMin = e.BudgetMin ?? 0,
                BudgetMax = e.BudgetMax ?? 0,

                Services = e.EnquiryServices?
                    .Where(es => es.Service != null)
                    .Select(es => es.Service!.ServiceName ?? string.Empty)
                    .ToList()
                    ?? new List<string>()
            }).ToList();
        }

    }
}
