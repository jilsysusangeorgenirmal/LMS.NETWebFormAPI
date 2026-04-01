
using LMS.NETWebFormAPI.Models;
using LMS.NETWebFormAPI.Repositories;
using LMS.NETWebFormAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json.Serialization;

namespace LMS.NETWebFormAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            //Json format 
            builder.Services.AddControllersWithViews()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNamingPolicy = null;
                    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
                    options.JsonSerializerOptions.WriteIndented = true; //Readabiltiy
                });

            //CORS Policy
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAllOrigin", builder =>
                {
                    builder.WithOrigins("http://localhost:4200")
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
                });
            });

            // Add services to the container.

            // 1- Connection String as Middleware
            builder.Services.AddDbContext<LoanManagementDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("WebAPIDBConnection")));

            // 2- Add Repository and Service config as Middleware
            //Add Scoped helps to create a instance based on interface and implementation.
            builder.Services.AddScoped<IAdminRepository, AdminRepositoryImpl>();
            builder.Services.AddScoped<IAdminService, AdminServiceImpl>();
            builder.Services.AddScoped<ICustomerRepository, CustomerRepositoryImpl>();
            builder.Services.AddScoped<ICustomerService, CustomerServiceImpl>();
            builder.Services.AddScoped<ILoanOfficerRepository, LoanOfficerRepositoryImpl>();
            builder.Services.AddScoped<ILoanOfficerService, LoanOfficerServiceImpl>();

            builder.Services.AddScoped<ILoginRepository, LoginRepositoryImpl>();
            builder.Services.AddScoped<ILoginService, LoginServiceImpl>();

            builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                // This removes the $id, $values, and $ref tags
                options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;

                // Optional: Makes the JSON easy to read in the browser
                options.JsonSerializerOptions.WriteIndented = true;
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //Register a JWT authentication schema
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(opt =>
                {
                    opt.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                    {
                        ValidateIssuer = true, //Ensures the token was issued by a trusted server
                        ValidateLifetime = true, //Ensures the token is not expired
                        ValidateAudience = true, //Ensures the token is intended for your application
                        ValidateIssuerSigningKey = true, //Ensures the token is sigend with a valid

                        ValidIssuer = builder.Configuration["Jwt:Issuer"], //Ensures the token was iisued by a trusted server
                        ValidAudience = builder.Configuration["Jwt:Issuer"],

                        //Uses a secret key(from appsettings.json) to validate token signature
                        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
                    };
                });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //Enable CORS
            app.UseCors("AllowAllOrigin");

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
