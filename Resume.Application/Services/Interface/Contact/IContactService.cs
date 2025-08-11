using Resume.Application.Dtos.Contact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Services.Interface.Contact
{
    public interface IContactService : IAsyncDisposable
    {
        Task<List<FilterContactDto>> GetAllMessages();
        Task<CreateContactResult> CreateContact(CreateContatctDto createContatct);
    }
}
