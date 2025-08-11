using Resume.Application.Dtos.Contact;
using Resume.Application.Dtos.Relation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resume.Application.Services.Interface.Relation
{
    public interface IRelationService:IAsyncDisposable
    {
        Task<List<FilterRelationDto>> GetAllMessages();
        Task<CreateRelationResult> SendNewMessage(CreateRelationDto command);

        Task<FilterRelationDto> GetMessage(long id);    
    }
}
