using Microsoft.Extensions.DependencyInjection;
using InterviewKillerDotNetApp.Extensions;
using InterviewKillerDotNetApp.Models;
using InterviewKillerDotNetApp.Services;

// DI Container Setup → Like ASP.NET Core
var services = new ServiceCollection();
services.AddAppServices();
var provider = services.BuildServiceProvider();

var unitOfWork = provider.GetRequiredService<IUnitOfWork>();

Console.WriteLine("INTERVIEW KILLER .NET 8 PROJECT - FULLY EXPLAINED\n");

// === DEMO START ===

var student = new Student
{
    Name = "Rahul Kumar",
    Email = "rahul@college.in",
    DateOfBirth = new DateTime(2001, 6, 15)
};

// Subscribe to Event
student.Enrolled += (sender, e) =>
    Console.WriteLine($"EVENT: {((Student)sender!).Name} enrolled in {e.Course} at {e.EnrolledAt:t}");

// Add via Repository
await unitOfWork.Students.AddAsync(student);
student.Enroll(new Course(1, "OOP in C#", 5));
student.Enroll(new Course(2, "Design Patterns", 4));

// Indexer Demo
Console.WriteLine($"\nIndexer: student[0] = {student[0]}");

// Polymorphism + Method Hiding
Person p1 = student;
Person p2 = new Teacher { Name = "Prof. Sharma", Department = "CSE", Email = "sharma@uni.edu" };

Console.WriteLine("\nPOLYMORPHISM DEMO:");
Console.WriteLine(p1.GetInfo());           // Calls Student version
Console.WriteLine(p1.GetTypeInfo());       // Override
Console.WriteLine(p2.GetInfo());
Console.WriteLine(((Teacher)p2).GetTypeInfo()); // new keyword = hiding

// LINQ + Pattern Matching
var topStudents = await unitOfWork.Students.GetAllAsync();
var result = topStudents
    .Where(s => s.EnrolledCourses.Any(c => c.Credits > 4))
    .OrderBy(s => s.Name)
    .ToList();

Console.WriteLine("\nTop Students (LINQ + Pattern Matching):");
foreach (var s in result)
    Console.WriteLine($"  {s}");

// Switch Expression + Pattern Matching
Console.WriteLine("\nPattern Matching:");
Console.WriteLine(p1 switch
{
    Student { EnrolledCourses.Count: > 1 } s => $"{s.Name} is a serious student!",
    Teacher t => $"{t.Name} is a professor",
    _ => "Unknown"
});

await unitOfWork.SaveChangesAsync();
Console.WriteLine("\nPROJECT RAN SUCCESSFULLY - YOU ARE INTERVIEW READY!");