using CommonLayer.CommonResponse;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Services;
using Travel_Together.Entity.Request;
using Travel_Together.Models;


namespace Contollers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController :ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger _logger;

        public AuthController(IAuthService authService , ILogger logger)
        {
            _authService = authService;
            _logger = logger;
        }


        [HttpPost("register")]
        public GeneralResponse<User> RegisteredUser([FromBody] RegistedRequest request)
        {
            try
            {
                var user = _authService.Register(request);
                
                return new GeneralResponse<User>
                {
                    Success = true,
                    Message = "User registered successfully",
                    Status = 200,
                    Data = user
                };
            }
            catch (Exception ex)
            {
                return new GeneralResponse<User>
                {
                    Success = false,
                    Message = ex.Message,
                    Status = 400,
                    Data = null
                };
            }
        }





    }
}
