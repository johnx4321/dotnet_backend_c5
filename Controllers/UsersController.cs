using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Data;
using UserManagementAPI.Helpers;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UsersController> _logger;

    public UsersController(ApplicationDbContext context, ILogger<UsersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// GET: api/users
    /// Retrieve all users
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<User>>> GetUsers()
    {
        try
        {
            _logger.LogInformation("Fetching all users");
            var users = await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .ToListAsync();
            return Ok(users);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch users");
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred while retrieving users." });
        }
    }

    /// <summary>
    /// GET: api/users/{id}
    /// Retrieve a specific user by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<User>> GetUser(int id)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid user ID" });

        try
        {
            _logger.LogInformation("Fetching user with ID: {UserId}", id);
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", id);
                return NotFound(new { message = $"User with ID {id} not found" });
            }

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch user with ID {UserId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred while retrieving the user." });
        }
    }

    /// <summary>
    /// POST: api/users
    /// Create a new user
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<User>> CreateUser([FromBody] User? user)
    {
        if (user == null)
            return BadRequest(new { message = "Request body is required" });

        var validationError = UserValidator.ValidateUserFields(
            user.FirstName, user.LastName, user.Email);

        if (validationError != null)
            return BadRequest(new { message = validationError });

        try
        {
            _logger.LogInformation("Creating new user with email: {Email}", user.Email);

            var existingUser = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email.ToLower() == user.Email.ToLower());

            if (existingUser != null)
            {
                _logger.LogWarning("User with email {Email} already exists", user.Email);
                return BadRequest(new { message = "Email already exists" });
            }

            var newUser = new User
            {
                FirstName = user.FirstName.Trim(),
                LastName = user.LastName.Trim(),
                Email = user.Email.Trim(),
                PhoneNumber = user.PhoneNumber?.Trim(),
                Department = user.Department?.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            _logger.LogInformation("User created successfully with ID: {UserId}", newUser.Id);

            return CreatedAtAction(nameof(GetUser), new { id = newUser.Id }, newUser);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while creating user with email {Email}", user.Email);
            return BadRequest(new { message = "Unable to create user. Email may already exist." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create user with email {Email}", user.Email);
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred while creating the user." });
        }
    }

    /// <summary>
    /// PUT: api/users/{id}
    /// Update an existing user
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] User? user)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid user ID" });

        if (user == null)
            return BadRequest(new { message = "Request body is required" });

        var validationError = UserValidator.ValidateUserFields(
            user.FirstName, user.LastName, user.Email);

        if (validationError != null)
            return BadRequest(new { message = validationError });

        try
        {
            _logger.LogInformation("Updating user with ID: {UserId}", id);

            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", id);
                return NotFound(new { message = $"User with ID {id} not found" });
            }

            if (user.Email.ToLower() != existingUser.Email.ToLower())
            {
                var emailExists = await _context.Users
                    .AsNoTracking()
                    .AnyAsync(u => u.Email.ToLower() == user.Email.ToLower() && u.Id != id);

                if (emailExists)
                {
                    _logger.LogWarning("Email {Email} already exists for another user", user.Email);
                    return BadRequest(new { message = "Email already exists" });
                }
            }

            existingUser.FirstName = user.FirstName.Trim();
            existingUser.LastName = user.LastName.Trim();
            existingUser.Email = user.Email.Trim();
            existingUser.PhoneNumber = user.PhoneNumber?.Trim();
            existingUser.Department = user.Department?.Trim();
            existingUser.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("User with ID {UserId} updated successfully", id);

            return Ok(new { message = "User updated successfully", user = existingUser });
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while updating user with ID {UserId}", id);
            return BadRequest(new { message = "Unable to update user. Email may already exist." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update user with ID {UserId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred while updating the user." });
        }
    }

    /// <summary>
    /// DELETE: api/users/{id}
    /// Delete a user by ID
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteUser(int id)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid user ID" });

        try
        {
            _logger.LogInformation("Deleting user with ID: {UserId}", id);

            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", id);
                return NotFound(new { message = $"User with ID {id} not found" });
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("User with ID {UserId} deleted successfully", id);

            return Ok(new { message = "User deleted successfully", userId = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete user with ID {UserId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "An error occurred while deleting the user." });
        }
    }
}
