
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

                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
