using Microsoft.EntityFrameworkCore;
using Project_API_ontwikkeling.Data;
using Project_API_ontwikkeling.Services.DatabaseService;
using Project_API_ontwikkeling.Services.InMemoryService;
using Project_API_ontwikkeling.Services.Interfaces;

namespace Project_API_ontwikkeling
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Schakelen tussen in-memory en database
            var useInMemory = builder.Configuration.GetValue<bool>("UseInMemory");

            if (useInMemory)
            {
                builder.Services.AddSingleton<ICityService, CityService>();
                builder.Services.AddSingleton<ICountryService, CountryService>();
                builder.Services.AddSingleton<IFastfoodChainService, FastfoodChainService>();
            }
            else
            {
                builder.Services.AddDbContext<AppDbContext>(options =>
                    options.UseMySql(
                        builder.Configuration.GetConnectionString("DefaultConnection"),
                        new MySqlServerVersion(new Version(8, 0, 27)) 
                    )
                );

                builder.Services.AddScoped<ICityService, CityDbService>();
                builder.Services.AddScoped<ICountryService, CountryDbService>();
                builder.Services.AddScoped<IFastfoodChainService, FastfoodChainDbService>();
            }

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
