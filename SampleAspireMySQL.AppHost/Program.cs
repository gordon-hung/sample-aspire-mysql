var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("mysql");
var mysqldb = mysql.AddDatabase("mysqldb");

var migration = builder.AddDotnetProject("sample-aspire-mysql-app-data-migration", "../SampleAspireMySQL.AppDataMigration/SampleAspireMySQL.AppDataMigration.csproj")
	.WithReference(mysqldb)
	.WaitFor(mysqldb)
	// /health only answers after Database.MigrateAsync() has finished, so dependants start on a migrated schema.
	.WithHttpHealthCheck("/health");

var seeding = builder.AddDotnetProject("sample-aspire-mysql-app-data-seeding", "../SampleAspireMySQL.AppDataSeeding/SampleAspireMySQL.AppDataSeeding.csproj")
	.WithReference(mysqldb)
	.WithEnvironment("migration-api", migration.GetEndpoint("https"))
	.WithExternalHttpEndpoints()
	.WaitFor(migration)
	.WithHttpHealthCheck("/health");

builder.AddDotnetProject("sample-aspire-mysql-app-restful", "../SampleAspireMySQL.AppRESTful/SampleAspireMySQL.AppRESTful.csproj")
	.WithReference(mysqldb)
	.WithEnvironment("seeding-api", seeding.GetEndpoint("https"))
	.WithExternalHttpEndpoints()
	.WaitFor(seeding);

await builder.Build().RunAsync().ConfigureAwait(false);
