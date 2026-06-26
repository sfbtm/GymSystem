
namespace GymSystem.Api.Models;
public class Exercise
{
    public int Id { get;set; }
    public required string Name { get;set; }
    public required string Description { get;set; }
    public User? User { get;set; }
    public int UserId { get;set; }
    public DateOnly CreatedAt { get;set; }
}