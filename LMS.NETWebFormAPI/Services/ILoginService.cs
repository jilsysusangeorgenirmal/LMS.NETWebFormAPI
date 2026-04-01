using LMS.NETWebFormAPI.Models;

namespace LMS.NETWebFormAPI.Services
{
    public interface ILoginService
    {
        public TblLogin AuthenticateUser(string username, string password);

    }
}
