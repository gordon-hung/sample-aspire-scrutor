var builder = DistributedApplication.CreateBuilder(args);

var mongo = builder.AddMongoDB("Mongo");
var mongodb = mongo.AddDatabase("Mongodb");

var redis = builder.AddRedis("Redis").WithRedisCommander();

builder.AddDotnetProject("sample-aspire-scrutor-restful", "../SampleAspireScrutor.RESTful/SampleAspireScrutor.RESTful.csproj")
	.WithReference(mongodb)
	.WithReference(redis)
	.WaitFor(mongodb)
	.WaitFor(redis);

await builder.Build().RunAsync().ConfigureAwait(false);
