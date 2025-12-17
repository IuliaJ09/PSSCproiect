using System;
using Proiect_PSSC.Domains.Exceptions;
namespace Proiect_PSSC.Domains.Models;

public class Order
{
    public int Id { get; }
        public string Name { get; }
        public DateTime PlacementDate { get; }

    
        private Order()
        {
            Id = 0;
            Name = string.Empty;
            PlacementDate = DateTime.MinValue;
        }

      
        public Order(int id, string name, DateTime placementDate)
        {
           
            if (!IsValidId(id))
            {
                throw new InvalidOrderException($"ID-ul comenzii ({id}) trebuie să fie pozitiv.");
            }
            if (!IsValidName(name))
            {
                throw new InvalidOrderException("Numele comenzii nu poate fi gol sau format doar din spații.");
            }

            if (!IsValidPlacementDate(placementDate))
            {
                throw new InvalidOrderException($"Data plasării ({placementDate}) nu poate fi în viitor.");
            }

            
            Id = id;
            Name = name;
            PlacementDate = placementDate;
        }


        private static bool IsValidId(int id) => id > 0;

        private static bool IsValidName(string? name) => !string.IsNullOrWhiteSpace(name);

        private static bool IsValidPlacementDate(DateTime date) => date <= DateTime.Now;

       
        public override string ToString() => $"Comanda #{Id} - Nume: {Name} - Dată: {PlacementDate:yyyy-MM-dd HH:mm}";

        public static bool TryParseOrder(int id, string? name, DateTime placementDate, out Order? order)
        {
            order = null;

            
            if (IsValidId(id) && IsValidName(name) && IsValidPlacementDate(placementDate))
            {
               try
                {
                    order = new Order(id, name!, placementDate);
                    return true;
                }
                catch (InvalidOrderException)
                {
                   
                    return false;
                }
            }

            return false;
        }
}