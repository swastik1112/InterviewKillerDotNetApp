namespace InterviewKillerDotNetApp.Models;

// Record = Immutable + Value Equality + Deconstructor
// Perfect for DTOs, API responses
// Interview: "When to use record vs class?"
public record Course(int Id, string Name, int Credits)
{
    public override string ToString() => $"{Name} [{Credits}cr]";
}