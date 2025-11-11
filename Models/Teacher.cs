namespace InterviewKillerDotNetApp.Models;

public class Teacher : Person
{
    public string Department { get; set; } = null!;

    public override string GetInfo() =>
        $"[Teacher] {Name} | Dept: {Department}";

    // METHOD HIDING using 'new' keyword
    // Interview Question: "Difference between new and override?"
    // new = Hides base method (compile-time)
    // override = Replaces base method (runtime)
    public new string GetTypeInfo() => "Hidden Method!";
}