using SampleAspireMySQL.MigrationEntry.Entities;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Controllers and Swagger (see SampleAspireMySQL.ServiceDefaults)
builder.AddWebApiDefaults();

builder.AddMySqlDbContext<MySqlContext>("mysqldb");
builder.Services.AddDbContextFactory<MySqlContext>(options =>
	options.UseMySql(
		serverVersion: new MySqlServerVersion(new Version(9, 0, 0)),
		mySqlOptionsAction: option => option
		.MigrationsHistoryTable("__migrations_history")
		.MigrationsAssembly("SampleAspireMySQL.MigrationEntry"))
	.LogTo(Console.WriteLine, LogLevel.Information)
	.EnableSensitiveDataLogging()
	.EnableDetailedErrors());

var app = builder.Build();

app.MapDefaultEndpoints();

app.UseWebApiDefaults();

var factory = app.Services.GetRequiredService<IDbContextFactory<MySqlContext>>();
using var context = await factory.CreateDbContextAsync().ConfigureAwait(false);
await context.Database.MigrateAsync().ConfigureAwait(false);

await app.RunAsync().ConfigureAwait(false);
