using GymMangment.Contexts;
using GymMangment.Extensions;
using GymMangment.Repositories.Classes;
using GymMangment.Repositories.Interfaces;
using GymMangment.Services.Classes;
using GymMangment.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymMangment
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Register DbContext with connection string from appsettings.json (Scoped by default)
            builder.Services.AddDbContext<GymDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Register Repository with Scoped lifetime (one instance per HTTP request)
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();

            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();

            builder.Services.AddScoped<IPlanService, PlanService>();

            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            builder.Services.AddScoped<IMembershipService, MembershipService>();

            builder.Services.AddScoped<IMemberService, MemberService>();

            builder.Services.AddScoped<ITrainerService, TrainerService>();

            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

            builder.Services.AddScoped<IAttachmentService, AttachmentService>();


            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.MigrateAndSeedAsync().GetAwaiter().GetResult();

            app.Run();

        }
    }
}