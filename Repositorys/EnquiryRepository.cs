using Brides_Of_Telugu.Models;
using Brides_Of_Telugu.Repositorys.IRepositorys;
using Microsoft.EntityFrameworkCore;

namespace Brides_Of_Telugu.Repositorys
{

    public class EnquiryRepository : IEnquiryRespository
    {
        private readonly AppDbContext _dbContext;

        public EnquiryRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task CreateEnquiry(Enquiry model)
        {
            await _dbContext.AddAsync(model);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Category>> GetCategoriesAsync()
        {
           var result = await _dbContext.Categories
           .Where(x =>  x.IsTrash==false&& x.IsActive==true)
           .OrderBy(x => x.CategoryName)
           .ToListAsync();
            return result;
        }
     
        public async Task<List<Location>> GetLocationsAsync()
        {
          var result =  await _dbContext.Locations
                .Where(x => x.IsTrash == false && x.IsActive == true)
                .OrderBy(x => x.CityName)
                .ToListAsync();
            return result;
        }

        public async Task<List<Service>> GetServicesAsync()
         {  var result= await _dbContext.Services
                .Where(x => x.IsTrash == false && x.IsActive == true)
                .OrderBy(x => x.ServiceName)
                .ToListAsync();
            return result;
        }
        public async Task<List<Enquiry>> GetAllEnquiriesAsync()
        {
            return await _dbContext.Enquiries
                .AsNoTracking()
                .Include(e => e.Location)
                .Include(e => e.Category)
                .Include(e => e.EnquiryServices)
                    .ThenInclude(es => es.Service)
                .Where(e => e.IsTrash == false)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

    }
}
