using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MongoDB.Models
{
    public class Payment
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("lastName")]
        public string LastName { get; set; } = null!;

        [BsonElement("phone")]
        public string Phone { get; set; } = null!;

        [BsonElement("paymentDate")]
        public DateTime PaymentDate { get; set; }

        [BsonElement("monthlyPayment")]
        public int MonthlyPayment { get; set; }

        [BsonElement("paymentSum")]
        public int PaymentSum { get; set; }

        [BsonElement("balance")]
        public int Balance { get; set; }
    }
}