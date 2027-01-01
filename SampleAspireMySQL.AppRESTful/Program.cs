using SampleAspireMySQL.MigrationEntry.Entities;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Controllers and Swagger (see SampleAspireMySQL.ServiceDefaults)
builder.AddWebApiDefaults();

builder.AddMySqlDbContext<MySqlContext>("mysqldb");

builder.Services
	.AddSampleAspireMySQLCore()
	.AddSampleAspireMySQLRepository();

var app = builder.Build();

app.MapDefaultEndpoints();

app.UseWebApiDefaults();

await app.RunAsync().ConfigureAwait(false);
