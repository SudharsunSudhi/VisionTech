using VisonTechs.Web.Models;

namespace VisonTechs.Web.Services;

public interface IContactService
{
    Task SaveAsync(ContactMessage message);
}
