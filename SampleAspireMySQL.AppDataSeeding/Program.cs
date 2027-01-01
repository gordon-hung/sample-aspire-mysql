using SampleAspireMySQL.Core.ApplicationServices;
using SampleAspireMySQL.MigrationEntry.Entities;
using MediatR;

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

using (var scope = app.Services.CreateScope())
{
	var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
	var password = "1qaz2wsx";

	if (await mediator.Send(new UserGetByUsernameRequest("gordon.hung")).ConfigureAwait(false) is null)
	{
		using var cts = new CancellationTokenSource();
		await mediator.Send(new UserAddRequest("gordon.hung", password), cts.Token).ConfigureAwait(false);
	}

	if (await mediator.Send(new UserGetByUsernameRequest("andy.lin")).ConfigureAwait(false) is null)
	{
		using var cts = new CancellationTokenSource();
		await mediator.Send(new UserAddRequest("andy.lin", password), cts.Token).ConfigureAwait(false);
	}
}

await app.RunAsync().ConfigureAwait(false);
