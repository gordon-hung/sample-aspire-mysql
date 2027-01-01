using System.Net.Mime;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.Extensions.Hosting;

/// <summary>
/// Web API plumbing shared by the migration, seeding and RESTful apps.
/// </summary>
public static class WebApiExtensions
{
	/// <summary>
	/// Adds controllers and Swagger.
	/// </summary>
	public static WebApplicationBuilder AddWebApiDefaults(this WebApplicationBuilder builder)
	{
		builder.Services
			.AddRouting(options => options.LowercaseUrls = true)
			.AddControllers(options =>
			{
				options.Filters.Add(new ProducesAttribute(MediaTypeNames.Application.Json));
				options.Filters.Add(new ConsumesAttribute(MediaTypeNames.Application.Json));
			})
			.AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

		// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
		builder.Services.AddEndpointsApiExplorer();
		builder.Services.AddSwaggerGen(c =>
		{
			foreach (var xmlFileName in Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory, "*.xml"))
			{
				c.IncludeXmlComments(xmlFileName);
			}
		});

		return builder;
	}

	/// <summary>
	/// Configures the HTTP request pipeline, with Swagger in development.
	/// </summary>
	public static WebApplication UseWebApiDefaults(this WebApplication app)
	{
		if (app.Environment.IsDevelopment())
		{
			app.UseSwagger();
			app.UseSwaggerUI();
		}

		app.UseHttpsRedirection();

		app.UseAuthorization();

		app.MapControllers();

		return app;
	}
}
