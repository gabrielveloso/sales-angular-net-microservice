using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MassTransit.Configuration;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Products.Domain.Entities;

namespace Products.Infrastructure
{
    public class MongoContext
    {
        public IMongoCollection<Product> Products { get; }

        public MongoContext(IOptions<MongoDbSettings> settings)
        {
            // Configure Product mapping if not already registered
            if (!BsonClassMap.IsClassMapRegistered(typeof(Product)))
            {
                BsonClassMap.RegisterClassMap<Product>(cm =>
                {
                    cm.AutoMap();
                    cm.MapIdProperty(p => p.Id)
                      .SetSerializer(new GuidSerializer(GuidRepresentation.Standard));
                });
            }

            var client = new MongoClient(
                settings.Value.ConnectionString);

            var db = client.GetDatabase(settings.Value.DatabaseName);

            Products = db.GetCollection<Product>(settings.Value.CollectionName);
        }
    }

}