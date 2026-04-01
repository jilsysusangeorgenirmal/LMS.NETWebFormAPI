using LMS.NETWebFormAPI.Models;

namespace LMS.NETWebFormAPI.Repositories
{
    public class LoginRepositoryImpl : ILoginRepository
    {
        //field
        private readonly LoanManagementDbContext _context;

        //DI
        public LoginRepositoryImpl(LoanManagementDbContext context)
        {
            _context = context;
        }


        //Select valid user
        public TblLogin ValidateUser(string username, string password)
        {
            if(_context !=null)
            {
                TblLogin? dbUser = _context.TblLogins.FirstOrDefault(
                    u => u.UserName == username && u.UserPassword == password);

                if(dbUser != null)
                {
                    return dbUser;
                }
            }
            return null;
        }
    }
}
