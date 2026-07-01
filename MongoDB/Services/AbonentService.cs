using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoDB.Models;

namespace MongoDB.Services
{
    public class AbonentService
    {
        private readonly IMongoCollection<Abonent> _abonents;

        public AbonentService(IOptions<DatabaseSettings> databaseSettings)
        {
            var mongoClient = new MongoClient(
                databaseSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(
                databaseSettings.Value.DatabaseName);

            _abonents = mongoDatabase.GetCollection<Abonent>(
                databaseSettings.Value.AbonentCollectionName);
        }

        public async Task<List<Abonent>> GetAsync() =>
            await _abonents.Find(_ => true).ToListAsync();

        public async Task<Abonent?> GetAsync(string id) =>
            await _abonents.Find(x => x.Id == id).FirstOrDefaultAsync();


        public async Task CreateAsync(Abonent abonent) =>
            await _abonents.InsertOneAsync(abonent);


        public async Task UpdateAsync(string id, Abonent abonent) =>
            await _abonents.ReplaceOneAsync(x => x.Id == id, abonent);


        public async Task RemoveAsync(string id) =>
            await _abonents.DeleteOneAsync(x => x.Id == id);


        public async Task<List<Abonent>> SearchByName(string lastName) =>
            await _abonents.Find(x => x.LastName == lastName).ToListAsync();


        public async Task<Abonent?> SearchByPhone(string phone) =>
            await _abonents.Find(x => x.Phone == phone).FirstOrDefaultAsync();
    }
}