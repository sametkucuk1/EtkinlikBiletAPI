using System;

namespace EtkinlikBiletAPI.Core.Entities
{
    public class Event : BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; } 
        public string Location { get; set; }
        public DateTime Date { get; set; }
        public int CategoryId { get; set; } 
        public Category Category { get; set; }
        public int stock { get; set; }
    }
}