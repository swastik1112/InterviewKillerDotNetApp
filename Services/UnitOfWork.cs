using InterviewKillerDotNetApp.Models;

namespace InterviewKillerDotNetApp.Services;

public class UnitOfWork : IUnitOfWork
{
    private readonly FileService _fileService;
    public IRepository<Student> Students { get; private set; }
    public IRepository<Teacher> Teachers { get; private set; }

    public UnitOfWork(FileService fileService)
    {
        _fileService = fileService;
        Students = new GenericRepository<Student>(fileService);
        Teachers = new GenericRepository<Teacher>(fileService);
    }

    public async Task<int> SaveChangesAsync() 
    {
        // Simulate EF Core SaveChanges
        Console.WriteLine("UnitOfWork: All changes saved!");
        return await Task.FromResult(1);
    }

    public void Dispose() => GC.SuppressFinalize(this);
}