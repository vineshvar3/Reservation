using Microsoft.EntityFrameworkCore;
using Reservation.Entity;

namespace Reservation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

             
            builder.Services.AddControllers();
            
            builder.Services.AddOpenApi();

            string cs = builder.Configuration.GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<ReservationDbcontext>(options =>
                options.UseSqlServer(cs));

            builder.Services.AddAutoMapper(typeof(Program));

            var app = builder.Build();


            
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseCors(policy => policy
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());
            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}