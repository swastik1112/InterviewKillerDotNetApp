using InterviewKillerDotNetApp.Models;

namespace InterviewKillerDotNetApp.Services;

// Generic Repository → Reusable for any entity
public class GenericRepository<T> : IRepository<T> where T : class, IEntity, new()
{
    private readonly List<T> _items = new(); // In-memory DB
    private readonly FileService _fileService;
    private readonly string _fileName;

    // Constructor Injection → Dependency Injection
    public GenericRepository(FileService fileService)
    {
        _fileService = fileService;
        _fileName = $"{typeof(T).Name}s.json"; // students.json, teachers.json
        LoadData(); // Load from file at startup
    }

    public async Task<T?> GetByIdAsync(int id) =>
        _items.FirstOrDefault(x => x.Id == id);

    public async Task<IEnumerable<T>> GetAllAsync() => _items;

    public async Task AddAsync(T entity)
    {
        entity.Id = _items.Count == 0 ? 1 : _items.Max(x => x.Id) + 1;
        _items.Add(entity);
        await SaveData();
    }

    public async Task UpdateAsync(T entity)
    {
        var index = _items.FindIndex(x => x.Id == entity.Id);
        if (index != -1)
        {
            _items[index] = entity;
            await SaveData();
        }
    }

    public async Task DeleteAsync(int id)
    {
        _items.RemoveAll(x => x.Id == id);
        await SaveData();
    }

    private async Task SaveData() =>
        await _fileService.SaveAsync(_items, _fileName);

    private void LoadData()
    {
        var task = _fileService.LoadAsync<T>(_fileName);
        task.Wait(); // Block until loaded
        _items.AddRange(task.Result);
    }
}