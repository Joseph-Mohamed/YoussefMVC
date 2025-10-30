using Demo.BusinessLogic.Mappings;
using Demo.BusinessLogic.Services.AttachmentService;
using Demo.BusinessLogic.Services.Classes;
using Demo.BusinessLogic.Services.EmailSender;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Data.Repositories.Classes;
using Demo.DataAccess.Data.Repositories.Interfaces;
using Demo.DataAccess.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo.Presentation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            #region DI Container
            builder.Services.AddControllersWithViews();
            //builder.Services.AddControllersWithViews(options => { 
            
            //options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            //});
            //V5!
            //2- life time [memory] 
            //Lifetimes [Objects] ==> AddScoped , AddSingleton , AddTransient
            //builder.Services.AddScoped<ApplicationDbContext>();
            //AddDbContext ==> Allow di DbContext
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {
                //options.UseSqlServer("ConnectionString");
                ////1st for connect with Db
                //options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnectionString"]);
                ////2nd for connect with Db
                //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnectionString"]);
                //3rd for connect with Db
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnectionString"));
                options.UseLazyLoadingProxies();
            });
            //V6!
            //ask u to create object from class imp IDepartmentRepository ==> new instance from DepartmentRepository
            //builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();

            //V7!
            //ask u to create object from class imp IDepartmentService ==> new instance from DepartmentService
            builder.Services.AddScoped<IDepartmentService, DepartmentService>();
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            //builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IEmailSender, EmailSender>();
            //builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);
            builder.Services.AddAutoMapper(Mapping => Mapping.AddProfile(new MappingProfile()));
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();
         
            builder.Services.ConfigureApplicationCookie(config =>
            {
                config.ExpireTimeSpan = TimeSpan.FromDays(2);
                config.LoginPath = "/Account/Login";
                config.LogoutPath = "/Account/Logout";
                config.AccessDeniedPath = "/Home/Error";
            });

            #endregion


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();//Middleware that make sure all requests secured in the deployment https 
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();//Login
            app.UseAuthorization();//Roles

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Register}/{id?}");

            app.Run();
        }
    }
}




//V4!
/*
 Department module
Model
==> Name , Code , Description [Properties Department]
==> Id , CreatedBy , CreatedOn , ModifiedBy , ModifiedOn , IsDeleted (Soft delete) [All models] [Parent class]
 */