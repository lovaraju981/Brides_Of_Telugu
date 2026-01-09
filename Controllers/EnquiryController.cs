using Brides_Of_Telugu.Requests;
using Brides_Of_Telugu.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Brides_Of_Telugu.Controllers
{
    [ApiController]
    [Route("api/enquiries")]
    public class EnquiryController : Controller
    {
        private readonly IEnquiryFormServices _enquiryFormServices;
        public EnquiryController(IEnquiryFormServices enquiryFormServices)
        {
            _enquiryFormServices = enquiryFormServices;
        }
        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateEnquiry(CreateEnquiryRequest request)
        {
            var result = await _enquiryFormServices.CreateEnquiry(request);
            return Ok(result);
        }
        [HttpGet("init")]
        public async Task<IActionResult> CreateInIt()
        {
            var result = await _enquiryFormServices.GetInitDataAsync();
            return Ok(result);
        }
        [HttpGet("getall")]
        public async Task<IActionResult> GetAllEnquiresAsync()
        {
            var result = await _enquiryFormServices.GetAllEnquiries();
            return Ok(result);
        }
    }
}
