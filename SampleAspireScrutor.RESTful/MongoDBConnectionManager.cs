using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace SampleAspireScrutor.RESTful;

internal class MongoDBConnectionManager(IMongoClient mongoClient)
{
	public IMongoClient MongoClient => mongoClient;
}
