using AutoMapper;
using DTOs;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        // The front end compares the response body to this text.
        private const string WeakPasswordMessage = "Weak password";
        private const string EmailTakenMessage = "Email is already taken";

        private readonly IUsersServices _usersService;
        private readonly IPasswordValidation _passwordValidation;
        private readonly IMapper _mapper;
        private readonly ILogger<UsersController> _logger;

        public UsersController(
            IUsersServices usersService,
            IPasswordValidation passwordValidation,
            IMapper mapper,
            ILogger<UsersController> logger)
        {
            _usersService = usersService;
            _passwordValidation = passwordValidation;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserDTOResponse>> Get(int id)
        {
            User? user = await _usersService.GetUserById(id);
            if (user == null)
                return NotFound();

            return Ok(_mapper.Map<UserDTOResponse>(user));
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDTOResponse>> PostLogin([FromBody] LogInUserDTO loginUserDTO)
        {
            LoginUser loginUser = _mapper.Map<LoginUser>(loginUserDTO);
            User? user = await _usersService.Login(loginUser);
            // The assignment asks a wrong email or password to return 204.
            if (user == null)
                return NoContent();

            _logger.LogInformation("User {UserId} logged in", user.Id);
            return Ok(_mapper.Map<UserDTOResponse>(user));
        }

        [HttpPost("signup")]
        public async Task<ActionResult<UserDTOResponse>> PostSignUp([FromBody] UserDTORequest userDTORequest)
        {
            if (IsWeakPassword(userDTORequest.Password))
                return BadRequest(WeakPasswordMessage);

            if (await _usersService.IsEmailTaken(userDTORequest.Email))
                return Conflict(EmailTakenMessage);

            User createdUser = await _usersService.SignUp(_mapper.Map<User>(userDTORequest));

            _logger.LogInformation("Added user {UserId}", createdUser.Id);
            UserDTOResponse userDTOResponse = _mapper.Map<UserDTOResponse>(createdUser);
            return CreatedAtAction(nameof(Get), new { id = userDTOResponse.Id }, userDTOResponse);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<UserDTOResponse>> Put(int id, [FromBody] UserDTORequest userDTORequest)
        {
            if (IsWeakPassword(userDTORequest.Password))
                return BadRequest(WeakPasswordMessage);

            if (await _usersService.IsNewEmailTaken(id, userDTORequest.Email))
                return Conflict(EmailTakenMessage);

            User? updatedUser = await _usersService.UpdateUser(id, _mapper.Map<User>(userDTORequest));
            if (updatedUser == null)
                return NotFound();

            _logger.LogInformation("Updated user {UserId}", id);
            return Ok(_mapper.Map<UserDTOResponse>(updatedUser));
        }

        private bool IsWeakPassword(string password)
        {
            return !_passwordValidation.IsStrongEnough(password);
        }
    }
}
