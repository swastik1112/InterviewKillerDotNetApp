using System.Collections.Generic;

namespace InterviewKillerDotNetApp.Models;

// Student inherits from Person → Inheritance
public class Student : Person
{
    public DateTime DateOfBirth { get; init; } // init = set only at creation (C# 9+)

    // Private backing field + ReadOnly collection → Encapsulation
    private readonly List<Course> _courses = new();
    public IReadOnlyList<Course> EnrolledCourses => _courses.AsReadOnly();

    // INDEXER - Access object like array → student[0]
    // Interview: "Have you used indexer?" → 99% say no!
    public Course this[int index] => _courses[index];

    // OVERRIDE abstract method → Runtime Polymorphism
    public override string GetInfo() =>
        $"[Student] {Name} | Age: {DateTime.Now.Year - DateOfBirth.Year} | Courses: {_courses.Count}";

    // OVERRIDE virtual method
    public override string GetTypeInfo() => "I'm a Student!";

    // CUSTOM EVENT - Real-time notification system
    // Used in WPF, Blazor, Microservices
    public event EventHandler<StudentEnrolledEventArgs>? Enrolled;

    // Method to trigger event
    public void Enroll(Course course)
    {
        _courses.Add(course);
        // Raise event → All subscribers get notified
        Enrolled?.Invoke(this, new StudentEnrolledEventArgs(course, DateTime.Now));
    }
}

// Custom EventArgs → Best practice
public class StudentEnrolledEventArgs : EventArgs
{
    public Course Course { get; }
    public DateTime EnrolledAt { get; }
    public StudentEnrolledEventArgs(Course course, DateTime time) =>
        (Course, EnrolledAt) = (course, time);
}