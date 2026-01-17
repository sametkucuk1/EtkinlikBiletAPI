using System.ComponentModel.Design;
using EtkinlikBiletAPI.Core.Entities;
using EtkinlikBiletAPI.Core.Interfaces;
using EtkinlikBiletAPI.Data.Repositories;


namespace EtkinlikBiletAPI.Service.Services
{
    public class EventService : Service<Event>
    {
        private readonly IGenericRepository<Event> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public EventService(IGenericRepository<Event> repository, IUnitOfWork unitOfWork)
            : base(repository, unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public override async Task<Event> AddAsync(Event entity)
        {
            if (string.IsNullOrEmpty(entity.Name))
            {
                throw new Exception("Etkinlik adı boş olamaz.");
            }

            if (entity.Price < 0)
            {
                throw new Exception("Fiyat 0'dan küçük olamaz.");
            }

            await _repository.AddAsync(entity);
            await _unitOfWork.CommitAsync();

            return entity;
        }

    }

}
