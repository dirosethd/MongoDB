using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MongoDB.Models;

namespace MongoDB.Services
{
    public class PaymentService
    {
        private readonly IMongoCollection<Payment> _payments;

        public PaymentService(IOptions<DatabaseSettings> databaseSettings)
        {
            var mongoClient = new MongoClient(
                databaseSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(
                databaseSettings.Value.DatabaseName);

            _payments = mongoDatabase.GetCollection<Payment>(
                databaseSettings.Value.PaymentCollectionName);
        }

        public async Task<List<Payment>> GetAsync() =>
            await _payments.Find(_ => true).ToListAsync();

        public async Task<Payment?> GetAsync(string id) =>
            await _payments.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Payment payment)
        {
            payment.Balance = payment.PaymentSum - payment.MonthlyPayment;
            await _payments.InsertOneAsync(payment);
        }

        public async Task UpdateAsync(string id, Payment payment)
        {
            payment.Balance = payment.PaymentSum - payment.MonthlyPayment;
            await _payments.ReplaceOneAsync(x => x.Id == id, payment);
        }

        public async Task RemoveAsync(string id) =>
            await _payments.DeleteOneAsync(x => x.Id == id);

        public async Task<List<Payment>> SearchByName(string lastName) =>
            await _payments.Find(x => x.LastName == lastName).ToListAsync();

        public async Task<List<Payment>> SearchByPhone(string phone) =>
            await _payments.Find(x => x.Phone == phone).ToListAsync();

        public async Task<List<Payment>> GetDebtors() =>
            await _payments.Find(x => x.Balance < 0).ToListAsync();
    }
}

