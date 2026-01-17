using System.ComponentModel;
using System.ComponentModel.Design;
using EtkinlikBiletAPI.Service.DTOs;
using EtkinlikBiletAPI.Core.Entities;
using EtkinlikBiletAPI.Core.Interfaces;
using EtkinlikBiletAPI.Service.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace EtkinlikBiletAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly IService<Event> _eventService;

        public EventController(IService<Event> eventService)
        {
            _eventService = eventService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var events = await _eventService.GetAllAsync();

            var eventsDto = events.Select(x => new EventDto
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                Date = x.Date,
                CategoryId = x.CategoryId,
                Stock = x.stock
            }).ToList();

            return Ok(eventsDto);


        }
        [HttpPost]
        public async Task<IActionResult> Save(EventDto eventDto)
        {
            var newEvent = new Event
            {
                Name = eventDto.Name,
                Price = eventDto.Price,
                Date = eventDto.Date,
                CategoryId = eventDto.CategoryId,
                stock = eventDto.Stock,
                Location = eventDto.Location,
            };

            await _eventService.AddAsync(newEvent);

            return Created("", null);
        }
    }


}