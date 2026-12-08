
using Microsoft.EntityFrameworkCore;
using VolunteerBoardMini.Data.Data;
using VolunteerBoardMini.Services.Contracts;
using VolunteerBoardMini.Web.Mappings;

namespace VolunteerBoardMini.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<VolunteerBoardDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<
                IVolunteerInitiativeService,
                VolunteerBoardMini.Services.VolunteerInitiativeService>();

            builder.Services.AddAutoMapper(typeof(WebProfile).Assembly);

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
