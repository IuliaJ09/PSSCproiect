using ProiectPSSC.Events;
using ProiectPSSC.Events.ServiceBus;
using ProiectPSSC.Domain.Repositories;
using ProiectPSSC.Domain.Workflows;
using Microsoft.Extensions.Azure;
using Microsoft.OpenApi.Models;

namespace ProiectPSSC.Api
{
  public class Program
  {
    public static void Main(string[] args)
    {
      WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

      // Add services to the container.

      // Register Repository (fully qualified to avoid namespace issues)
      builder.Services.AddScoped<IOrderRepository, ProiectPSSC.Data.Repositories.OrderRepository>();

      builder.Services.AddTransient<ProcessOrderWorkflow>();

      // Service Bus NOT NEEDED for this application
      // Workflow is SYNCHRONOUS: Validate → Invoice → Ship (all in same request)
      // Using NullEventSender to log events without sending to external service
      builder.Services.AddSingleton<IEventSender, ProiectPSSC.Api.Services.NullEventSender>();

      // Service Bus configuration removed - causes 500 errors and is not needed
      // Uncomment below ONLY if you need asynchronous processing in separate services:
      // builder.Services.AddSingleton<IEventSender, ServiceBusTopicEventSender>();
      // builder.Services.AddAzureClients(client =>
      // {
      //   client.AddServiceBusClient(builder.Configuration.GetConnectionString("ServiceBus"));
      // });

      builder.Services.AddHttpClient();

      builder.Services.AddControllers();

      // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
      builder.Services.AddEndpointsApiExplorer();
      builder.Services.AddSwaggerGen(c =>
      {
        c.SwaggerDoc("v1", new OpenApiInfo { Title = "Example.Api", Version = "v1" });
      });


      WebApplication app = builder.Build();

      // Configure the HTTP request pipeline.
      if (app.Environment.IsDevelopment())
      {
        app.UseSwagger();
        app.UseSwaggerUI();
      }

      app.UseHttpsRedirection();

      app.UseAuthorization();


      app.MapControllers();

      app.Run();
    }
  }
}