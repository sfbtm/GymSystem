
namespace GymSystem.Api.Models;

public class RoutineExercise
{
    public int Id { get;set; }

    public Routine? Routine { get;set; }

    public required string RoutineId { get;set; }

    public Exercise? Exercise { get;set; }

    public required string ExerciseId { get;set; }

    public int TargetSets { get;set; }

    public int TargetReps { get;set; }

}