using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneManagement.Application.DTOs;
using ZoneManagement.Application.Interfaces;

namespace ZoneManagement.Application.Services
{
    public class TitleService : ITitleService
    {
        private readonly ITitleRepository _repository;

        public TitleService(ITitleRepository repository)
        {
            _repository = repository;
        }

        public Task<TitleResponseDTO> GetTitle()
        {
            return _repository.GetTitle();
        }
    }
}
