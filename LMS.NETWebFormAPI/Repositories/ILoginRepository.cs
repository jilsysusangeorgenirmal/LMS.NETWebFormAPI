using LMS.NETWebFormAPI.Models;

namespace LMS.NETWebFormAPI.Repositories
{
    public interface ILoginRepository
    {
        //select user details by using username and password
        public TblLogin ValidateUser(string username, string password);
    }
}
