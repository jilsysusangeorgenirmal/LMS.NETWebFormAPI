using LMS.NETWebFormAPI.Models;
using LMS.NETWebFormAPI.Repositories;

namespace LMS.NETWebFormAPI.Services
{
    public class LoginServiceImpl : ILoginService
    {
        //Field
        private readonly ILoginRepository _loginRepository;
        private readonly ILogger<LoginServiceImpl> _logger;

        //DI
        public LoginServiceImpl(ILoginRepository loginRepository, ILogger<LoginServiceImpl> logger)
        {
            _loginRepository = loginRepository;
            _logger = logger;
        }

        public TblLogin AuthenticateUser(string username, string password)
        {
            var user = _loginRepository.ValidateUser(username, password);

            if(user == null)
            {
                _logger.LogWarning($"Authentication failed for user: {username}.Invalid username");
                //throw new UnauthorizedAccessException("Invalid username or password");
                return new TblLogin();
            }

            //log successfull authentication
            _logger.LogInformation($"User {username} sucessfully authenticated");
            return user;
        }
    }
}
