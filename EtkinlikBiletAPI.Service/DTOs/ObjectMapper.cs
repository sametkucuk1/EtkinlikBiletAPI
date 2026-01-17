
using EtkinlikBiletAPI.Core.Entities;
using EtkinlikBiletAPI.Service.DTOs;

namespace EtkinlikBiletAPI.Service.Mapping
{
    public static class ObjectMapper
    {
        public static EventDto ToDto(this Event eventEntity)
        {
            if (eventEntity == null) return null;
            
            return new EventDto
            {
                Id = eventEntity.Id,
                Name = eventEntity.Name,
                Price = eventEntity.Price,
                Stock = eventEntity.stock,
                Date = eventEntity.Date,
                CategoryId = eventEntity.CategoryId
            };

        }
        public static Event ToEntity(this EventDto eventDto)
        {
            if (eventDto == null) return null;

            return new Event
            {
                Id = eventDto.Id, 
                Name = eventDto.Name,
                Price = eventDto.Price,
                stock = eventDto.Stock,
                Date = eventDto.Date,
                CategoryId = eventDto.CategoryId,
                Location = eventDto.Location,

            };
    }
}
}