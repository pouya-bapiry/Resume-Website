using Microsoft.EntityFrameworkCore;
using Resume.Application.Dtos.Contact;
using Resume.Application.Dtos.Relation;
using Resume.Application.Dtos.User;
using Resume.Application.Services.Interface.Relation;
using Resume.Application.Utilities;
using Resume.Domain.Entities.Contact;
using Resume.Domain.Entities.Experience;
using Resume.Domain.Entities.Relation;
using Resume.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Services.implementation
{
    public class RelationService : IRelationService
    {
        private readonly IGenericRepository<Relation> _relationRepository;
        public RelationService(IGenericRepository<Relation> genericRepository)
        {
            _relationRepository = genericRepository;
        }

        public async Task<List<FilterRelationDto>> GetAllMessages()
        {
            return await _relationRepository
                  .GetQuery()
                  .AsQueryable()
                  .Where(x => !x.isDelete)
                  .Select(x => new FilterRelationDto
                  {
                      Id = x.Id,
                      Fullname = x.Fullname,
                      Email = x.Email,
                      Message = x.Message,
                      CreateDate = x.CreateDate.ToStringShamsiDate()
                  }).OrderByDescending(x => x.Id).ToListAsync();
        }

        public async Task<CreateRelationResult> SendNewMessage(CreateRelationDto command)
        {
            var newMessage = new Relation
            {
                MapAddress = command.MapAddress,
                Fullname = command.Fullname,
                Email = command.Email,
                Message = command.Message,

            };

            await _relationRepository.AddEntity(newMessage);
            await _relationRepository.SaveChanges();

            return CreateRelationResult.Success;

           
        }

        public async Task<FilterRelationDto> GetMessage(long id)
        {
            var message = await _relationRepository.GetQuery().AsQueryable().FirstOrDefaultAsync(x => x.Id == id);

            if (message == null)
            {
                return new FilterRelationDto();
            }



            return new FilterRelationDto
            {
                Id = id,
                Message = message.Message,
                Fullname=message.Fullname

            };
        }

        public async ValueTask DisposeAsync()
        {
            if (_relationRepository != null)
            
            {
            await _relationRepository.DisposeAsync();
            }

        }

       
    }
}
