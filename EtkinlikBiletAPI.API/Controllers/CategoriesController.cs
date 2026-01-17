using EtkinlikBiletAPI.Core.Entities;
using EtkinlikBiletAPI.Core.Interfaces;
using EtkinlikBiletAPI.Service.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace EtkinlikBiletAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IService<Category> _service;

        public CategoriesController(IService<Category> service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryDto categoryDto)
        {
            var category = new Category
            {
                Name = categoryDto.Name
            };

            var newCategory = await _service.AddAsync(category);
            return Ok(newCategory);
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
             var categories = await _service.GetAllAsync();
             return Ok(categories);
        }
    }
}