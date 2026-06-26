
namespace GymSystem.Api.Models;

public class ExerciseSet
{
    public int Id { get; set; }

    public WorkoutSession? WorkoutSession { get;set; }

    public int WorkoutSessionId { get; set; }

    public Exercise? Exercise { get; set; }

    public int ExerciseId { get; set; }

    public decimal Weight {get; set;}


}