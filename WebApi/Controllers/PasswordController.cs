using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {
        private readonly IPasswordValidation _passwordValidity;

        public PasswordController(IPasswordValidation passwordValidity)
        {
            _passwordValidity = passwordValidity;
        }

        // POST api/<PasswordController>
        [HttpPost]
        public ActionResult<int> Post([FromBody] string password)
        {
            return Ok(_passwordValidity.GetPasswordStrength(password));
        }
    }
}
