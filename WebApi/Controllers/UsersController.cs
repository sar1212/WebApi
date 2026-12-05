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
        public async Task<ActionResult<UserDTOResponse>> PostLogin([FromBody] LogInUserDTO loginUserDTO)
        {
            LoginUser loginUser = _mapper.Map<LoginUser>(loginUserDTO);
            User user =await _usersService.Login(loginUser);
            if (user != null)
            {
                _logger.LogInformation($"Login attempted with user name: {loginUser.Email}, and password: {loginUser.Password}");
                UserDTOResponse userDTO = _mapper.Map<UserDTOResponse>(user);
                return Ok(userDTO);
            }
            return NoContent();
        }

        [HttpPost("signup")]
        public async Task<ActionResult<UserDTOResponse>> PostSignUp([FromBody] UserDTORequest userDTO)
        {
            User user = _mapper.Map<User>(userDTO);
            if(_passwordService.GetPasswordStrength(user.Password) <= 2)
                return BadRequest("Weak password");
            user = await _usersService.SignUp(user);
            if (user == null)
                return BadRequest();
            UserDTOResponse responseUser = _mapper.Map<UserDTOResponse>(user);
            return CreatedAtAction(nameof(Get), new { id = responseUser.Id }, responseUser);
        }




        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] UserDTORequest userToUpdate)
        {
            
            if (_passwordService.GetPasswordStrength(userToUpdate.Password) <= 2)
                return BadRequest("Weak password");
            try
            {
                User user = _mapper.Map<User>(userToUpdate);
                user.Id = id;
                var result = _usersService.UpdateUser(user, id);
                if (result!=null)
                    return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message, e);
            }
            return StatusCode(500);

        }


    }
}
