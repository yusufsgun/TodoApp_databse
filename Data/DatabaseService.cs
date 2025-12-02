using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CetTodoApp.Data;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;

    public DatabaseService()
    {
    }

    public async Task InitializeAsync()
    {
        if (_database != null)
            return;

        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "TodoApp.db");
        _database = new SQLiteAsyncConnection(databasePath);

        await _database.CreateTableAsync<TodoItem>();
    }

    public async Task<List<TodoItem>> GetItemsAsync()
    {
        if (_database == null) await InitializeAsync();
        return await _database!.Table<TodoItem>().ToListAsync();
    }

    
    public async Task<List<TodoItem>> GetActiveItemsAsync()
    {
        if (_database == null) await InitializeAsync();

       
        var allItems = await _database!.Table<TodoItem>().ToListAsync();

        
        var oneDayAgo = DateTime.Now.Date.AddDays(-1);

        var filteredItems = allItems.Where(x =>
            !x.IsComplete ||
            (x.IsComplete && x.DueDate.Date >= oneDayAgo))
            .ToList();

        return filteredItems;
    }

    public async Task<TodoItem> GetItemAsync(int id)
    {
        if (_database == null) await InitializeAsync();
        return await _database!.Table<TodoItem>()
            .Where(i => i.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveItemAsync(TodoItem item)
    {
        if (item.Id != 0)
        {
            return await _database!.UpdateAsync(item);
        }
        else
        {
            return await _database!.InsertAsync(item);
        }
    }

    public async Task<int> DeleteItemAsync(TodoItem item)
    {
        return await _database!.DeleteAsync(item);
    }

    public async Task<int> UpdateCompletionStatusAsync(TodoItem item)
    {
        item.IsComplete = !item.IsComplete;
        return await _database!.UpdateAsync(item);
    }
}