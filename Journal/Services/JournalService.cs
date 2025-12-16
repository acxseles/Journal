using StackExchange.Redis;
using System.Text.Json;
using Journal.Models;

namespace Journal.Services
{
    public class JournalService
    {
        private readonly IDatabase _db;
        private const int CacheMinutes = 5;
        private const string Prefix = "ivan_journal_";

        public JournalService(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }

        public async Task<List<ClassJournal>> GetAllAsync()
        {
            var server = _db.Multiplexer.GetServer("localhost", 6379);
            var keys = server.Keys(pattern: $"{Prefix}*");

            var result = new List<ClassJournal>();

            foreach (var key in keys)
            {
                var value = await _db.StringGetAsync(key);
                if (value.HasValue)
                    result.Add(JsonSerializer.Deserialize<ClassJournal>(value));
            }

            return result;
        }

        public async Task AddAsync(ClassJournal journal)
        {
            var key = Prefix + journal.Id;
            await _db.StringSetAsync(
                key,
                JsonSerializer.Serialize(journal),
                TimeSpan.FromMinutes(CacheMinutes) // TTL = 5 минут ✔
            );
        }

        public async Task DeleteAsync(string id)
        {
            await _db.KeyDeleteAsync(Prefix + id);
        }
    }
}
