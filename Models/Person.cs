namespace InterviewKillerDotNetApp.Models;

// Abstract class - Cannot be instantiated directly
// Forces derived classes to implement GetInfo()
public abstract class Person : IEntity
{
    public int Id { get; set; } // Auto-implemented property
    public string Name { get; set; } = null!; // null! = "I know it's not null at runtime"
    public string Email { get; set; } = null!;

    // ABSTRACT METHOD - Must be overridden in child classes
    // This enables Runtime Polymorphism
    public abstract string GetInfo();

    // VIRTUAL METHOD - Can be overridden, but has default behavior
    public virtual string GetTypeInfo() => "Person Base";

    // SEALED ToString - Cannot be overridden further
    // Interview: "Why seal ToString?" → Performance + Prevent bugs
    public sealed override string ToString() => $"{Name} ({GetType().Name})";
}