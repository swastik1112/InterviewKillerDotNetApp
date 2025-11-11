using InterviewKillerDotNetApp.Models;

namespace InterviewKillerDotNetApp.Services;

// Generic Interface with constraints
// where T : class, IEntity, new() → Only classes with Id and parameterless ctor
public interface IRepository<T> where T : class, IEntity, new()
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}