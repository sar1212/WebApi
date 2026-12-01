using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Services;
using Entity;
using AutoMapper;
using DTOs;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UsersController : ControllerBase
    {
        private readonly IUsersServices _usersService;
        private IPasswordValidation _passwordService;
        private readonly ILogger<UsersController> _logger;
        private readonly IMapper _mapper;
        public UsersController(IUsersServices usersService, IPasswordValidation passwordService, ILogger<UsersController> logger, IMapper mapper)
        {
            _usersService = usersService;
            _passwordService = passwordService;
            _logger = logger;
            _mapper = mapper;
            _logger.LogInformation($"the application started to run at {DateTime.Now}.");
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTOResponse>> Get(int id)
        {
            User user=await _usersService.GetUserById(id);
            if (user != null)
            { 
                UserDTOResponse userDto = _mapper.Map<UserDTOResponse>(user);
                return Ok(userDto);
            }
            return NoContent();
        }

        // POST api/<UsersController>
        [HttpPost("login")]
        public async Task<ActionResult<User>> PostLogin([FromBody] LoginUser loginUser)
        {
            User user =await _usersService.Login(loginUser);
            if (user != null)
            {
                _logger.LogInformation($"Login attempted with user name: {loginUser.Email}, and password: {loginUser.Password}");
                return Ok(user);
            }
            return NoContent();
        }

        [HttpPost("signup")]
        public async Task<ActionResult<User>> PostSignUp([FromBody] User user)
        {
            var result =  _passwordService.GetPasswordStrength(user.Password);

            Console.WriteLine($"Password score: {result.Score}");

            if (result.Score < 2)
            {
                return BadRequest("Password is too weak.");
            }
            var saved = await _usersService.SignUp(user);
            return CreatedAtAction(nameof(Get), new { id = saved.Id }, saved);
        }




        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] User userToUpdate)
        {
            
            if (_passwordService.GetPasswordStrength(userToUpdate.Password).Score <= 2)
                return BadRequest("Weak password");
            try
            {
                userToUpdate.Id = id;
                var result = await _usersService.UpdateUser(userToUpdate, id);
                if (result!=null)
                    return Ok();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return StatusCode(500);

        }

        // DELETE api/<UsersController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}

        [HttpPost("CheckPassword")]
        public int PasswordCheck([FromBody] string password)
        {
            return _passwordService.GetPasswordStrength(password).Score;
        }

    }
}
