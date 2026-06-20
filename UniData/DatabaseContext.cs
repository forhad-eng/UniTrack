using SQLite;
using UniTrack.Models;

namespace UniTrack.UniData
{
    public class DatabaseContext
    {
        private SQLiteAsyncConnection? _database;
        private readonly string _dbPath;
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        public DatabaseContext(string dbPath)
        {
            _dbPath = dbPath;
        }

        public async Task<SQLiteAsyncConnection> GetDatabaseAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                if (_database == null)
                {
                    _database = new SQLiteAsyncConnection(_dbPath);
                    await _database.CreateTableAsync<Assignment>();
                }
                return _database;
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}