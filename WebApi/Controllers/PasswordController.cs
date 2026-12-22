using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {
        private readonly IPasswordValidation _passwordValidation;

        public PasswordController(IPasswordValidation passwordValidation)
        {
            _passwordValidation = passwordValidation;
        }

        [HttpPost]
        public ActionResult<int> Post([FromBody] string password)
        {
            return Ok(_passwordValidation.GetPasswordStrength(password));
        }
    }
}
