using Microsoft.EntityFrameworkCore;

namespace GymSystem.Api.Data;

public static class DataExtensions
{
    public static void AddGymContext ( this WebApplicationBuilder builder)
    {
        var connString = builder.Configuration.GetConnectionString("DefaultConnection");

        builder.Services.AddDbContext<GymContext>(options =>
        {
            options.UseMySql(
                connString,
                ServerVersion.AutoDetect(connString)
            );
        });
    }
}