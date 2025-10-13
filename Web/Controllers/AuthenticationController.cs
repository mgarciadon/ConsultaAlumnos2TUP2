using Application.models;
using Application.models.Request;
using Domain.Data.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    [Route("api/Authentication")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        public AuthenticationController(IAuthenticationService authenticationService) {
            _authenticationService = authenticationService;
        }

        [HttpPost]
        public ActionResult<TokenResponse> Login(AuthenticationDTO authenticationDTO)
        {
            return Ok(_authenticationService.Authenticate(authenticationDTO));
        }
    }
}
