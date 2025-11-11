namespace InterviewKillerDotNetApp.Models;

// Marker Interface - Used to identify entities with Id
// Interview Question: "Why marker interface?" → For constraints in generics
public interface IEntity
{
    int Id { get; set; } // Primary key - Common in EF Core, Repository Pattern
}