using Microsoft.AspNetCore.Mvc;
using TestVertical.Core.Entities;
using TestVertical.Core.Interfaces;

namespace TestVertical.Api.Controllers;

[ApiController]
[Route("api/[controller]")] // La URL base será: api/users
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    // Inyectamos el servicio a través de su interfaz desde el almacén (.Services)
    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    // 1. GET: api/users (Obtener todos los usuarios)
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users); // Retorna HTTP 200 OK con la lista de usuarios
    }

    // 2. GET: api/users/5 (Obtener un usuario por ID)
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
        {
            return NotFound($"User with ID {id} not found."); // Retorna HTTP 404
        }
        return Ok(user);
    }

    // 3. POST: api/users (Crear un usuario)
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] User user)
    {
        if (user == null)
        {
            return BadRequest("User data is null."); // Retorna HTTP 400
        }

        var createdUser = await _userService.CreateUserAsync(user);
        
        // Retorna HTTP 201 Created y le dice al cliente dónde puede consultar el nuevo objeto
        return CreatedAtAction(nameof(GetById), new { id = createdUser.Id }, createdUser);
    }

    // 4. PUT: api/users/5 (Actualizar un usuario completo)
    [HttpPost("{id}")] // O puedes usar [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] User user)
    {
        try
        {
            await _userService.UpdateUserAsync(id, user);
            return NoContent(); // Retorna HTTP 204 (Éxito, sin contenido que devolver)
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // 5. DELETE: api/users/5 (Eliminar un usuario)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _userService.DeleteUserAsync(id);
        return NoContent(); // Retorna HTTP 204
    }
}