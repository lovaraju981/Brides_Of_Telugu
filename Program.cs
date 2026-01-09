
using Brides_Of_Telugu.Models;
using Brides_Of_Telugu.Repositorys;
using Brides_Of_Telugu.Repositorys.IRepositorys;
using Brides_Of_Telugu.Services;
using Brides_Of_Telugu.Services.IServices;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace Brides_Of_Telugu
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(options =>
                   options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
            //services
            builder.Services.AddScoped<IEnquiryFormServices, EnquiryFormServices>();

            //Respository

            builder.Services.AddScoped<IEnquiryRespository, EnquiryRepository>();

            // Add services to the container.

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Brides_Of_Telugu",
                    Version = "v1",
                    Description = "API documentation"
                });
            });

                builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();


            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "BrideOfTelugu API V1");
                c.RoutePrefix = "swagger"; 
            });
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
