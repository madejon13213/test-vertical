using TestVertical.Core.Entities;
using TestVertical.Core.Interfaces;

namespace TestVertical.Core.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _userRepository.GetAllAsync();
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _userRepository.GetByIdAsync(id);
    }

    public async Task<User> CreateUserAsync(User user)
    {
        // Aquí podrías meter lógica de negocio en el futuro, por ejemplo:
        // Validar si el email ya existe, cifrar contraseñas, etc.
        
        await _userRepository.AddAsync(user);
        return user;
    }

    public async Task UpdateUserAsync(int id, User user)
    {
        var existingUser = await _userRepository.GetByIdAsync(id);
        if (existingUser == null)
        {
            throw new KeyNotFoundException($"User with ID {id} not found.");
        }

        existingUser.Name = user.Name;
        existingUser.Email = user.Email;

        await _userRepository.UpdateAsync(existingUser);
    }

    public async Task DeleteUserAsync(int id)
    {
        await _userRepository.DeleteAsync(id);
    }
}