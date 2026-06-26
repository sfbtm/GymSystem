using Microsoft.EntityFrameworkCore;

namespace GymSystem.Api.Data;

public class GymContext(DbContextOptions<GymContext> options) :
    DbContext(options)
{
    
}