using System.Collections.Generic;
using System.Dynamic; 

namespace EtkinlikBiletAPI.Core.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Event> Events { get; set;}
    }
}