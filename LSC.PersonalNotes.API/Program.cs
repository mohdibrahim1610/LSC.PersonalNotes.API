
using LSC.PersonalNotes.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace LSC.PersonalNotes.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // Configure CORS for Angular dev (http://localhost:4200)
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: "AllowAngularDev",
                    policy =>
                    {
                        // In development allow any origin to avoid CORS issues from localhost variants.
                        if (builder.Environment.IsDevelopment())
                        {
                            policy.AllowAnyOrigin()
                                  .AllowAnyHeader()
                                  .AllowAnyMethod();
                        }
                        else
                        {
                            policy.WithOrigins("http://localhost:4200", "http://127.0.0.1:4200")
                                  .AllowAnyHeader()
                                  .AllowAnyMethod();
                        }
                    });
            });

            // Add services to the container.
            builder.Services.AddDbContext<PersonalNotesContext>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DbConnect"),
                    providerOptions => providerOptions.EnableRetryOnFailure()
                )
                .EnableSensitiveDataLogging()
                .EnableDetailedErrors();
            });

            // application services
            builder.Services.AddScoped<LSC.PersonalNotes.Application.Interfaces.ICategoryService, LSC.PersonalNotes.Infrastructure.Services.CategoryService>();
            builder.Services.AddScoped<LSC.PersonalNotes.Application.Interfaces.INoteService, LSC.PersonalNotes.Infrastructure.Services.NoteService>();
            builder.Services.AddScoped<LSC.PersonalNotes.Application.Interfaces.IUserProfileService, LSC.PersonalNotes.Infrastructure.Services.UserProfileService>();





            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // Use routing explicitly then enable CORS so it applies to mapped endpoints
            app.UseRouting();

            app.UseCors("AllowAngularDev");

            app.UseAuthorization();

            app.MapControllers();

            // Map OpenAPI endpoints after CORS so swagger requests also get CORS headers in dev
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.Run();
        }
    }
}
