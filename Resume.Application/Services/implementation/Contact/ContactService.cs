using Microsoft.EntityFrameworkCore;
using Resume.Application.Dtos.Contact;
using Resume.Application.Services.Interface.Contact;
using Resume.Application.Utilities;
using Resume.Domain.Entities.Contact;
using Resume.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Services.implementation
{
    public class ContactService : IContactService
    {
        #region Fields
        private readonly IGenericRepository<Contact> _contactRepository;

        public ContactService(IGenericRepository<Contact> contactRepository)
        {
            _contactRepository = contactRepository;
        }


        #endregion

        #region Getall
        public async Task<List<FilterContactDto>> GetAllMessages()
        {
            var message = await _contactRepository.GetQuery().AsQueryable().Where(x => !x.isDelete).Select(x => new FilterContactDto
            {
                Id = x.Id,
                Fullname = x.Fullname,
                Email = x.Email,
                Message = x.Message,
                CreateDate = DateTime.Now.ToStringShamsiDate(),
            }).OrderByDescending(x=>x.Id).ToListAsync();
            return message;
        }
        #endregion

        #region Create
        public async Task<CreateContactResult> CreateContact(CreateContatctDto createContatct)
        {
            var contact = new Contact
            {
                Fullname = createContatct.Fullname,
                Email = createContatct.Email,     
                Message = createContatct.Message,

            };
            await _contactRepository.AddEntity(contact);
            await _contactRepository.SaveChanges();
            return CreateContactResult.Success;
        }
        #endregion

        #region dispose
        public async ValueTask DisposeAsync()
        {
            if (_contactRepository != null)
            {
                _contactRepository.DisposeAsync();
            }
        }

        
        #endregion

    }
}
