using System;
using System.Threading.Tasks;
using Dapper;
using ProiectPSSC.Domain.Models;
using ProiectPSSC.Domain.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ProiectPSSC.Data.Repositories
{
  public class OrderRepository : IOrderRepository
  {
    private readonly string connectionString;

    public OrderRepository(IConfiguration configuration)
    {
      connectionString = configuration.GetConnectionString("DefaultConnection") 
        ?? throw new InvalidOperationException("DefaultConnection not found in configuration");
    }

    public async Task SaveOrderAsync(Order.ShippedOrder order)
    {
      using var connection = new SqlConnection(connectionString);
      
      var sql = @"
        INSERT INTO [dbo].[Order] 
          (OrderId, OrderName, PlacementDate, ValidationDate, InvoiceDate, ShipmentDate, Status)
        VALUES 
          (@OrderId, @OrderName, @PlacementDate, @ValidationDate, @InvoiceDate, @ShipmentDate, @Status)";

      await connection.ExecuteAsync(sql, new
      {
        OrderId = order.OrderId,
        OrderName = order.OrderName,
        PlacementDate = order.PlacementDate,
        ValidationDate = order.ValidationDate, // Now using actual validation timestamp
        InvoiceDate = order.InvoiceDate,
        ShipmentDate = order.ShipmentDate,
        Status = "Shipped" // Order reached final state
      });
    }
  }
}

