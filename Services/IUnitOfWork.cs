// IUnitOfWork.cs
using InterviewKillerDotNetApp.Models;

namespace InterviewKillerDotNetApp.Services;

// Unit of Work → Groups multiple repositories
// Interview: "Why UnitOfWork?" → Single Save, Transaction support
public interface IUnitOfWork : IDisposable
{
    IRepository<Student> Students { get; }
    IRepository<Teacher> Teachers { get; }
    Task<int> SaveChangesAsync();
}