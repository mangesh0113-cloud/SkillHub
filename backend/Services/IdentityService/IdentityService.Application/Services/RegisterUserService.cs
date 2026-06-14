using IdentityService.Application.Dto;
using IdentityService.Application.Interfaces;
using IdentityService.Application.Services;
using IdentityService.Domain.Entities;

namespace IdentityService.Application.Services;

public class RegisterUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IRoleRepository _roleRepository;

    public RegisterUserService(IUserRepository userRepository, IPasswordHasher passwordHasher, IRoleRepository roleRepository)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _roleRepository = roleRepository;
    }

    public async Task<RegisterUserResponse> RegisterAsync(RegisterUserRequest request)
    {
        if (await _userRepository.EmailExistsAsync(request.Email))
        {
            return new RegisterUserResponse
            {
                UserId = Guid.Empty,
                Email = request.Email,
                Message = "Email already exists"
            };
        }

        var passwordHash = _passwordHasher.HashPassword(request.Password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            PasswordHash = passwordHash,
            IsActive = true
        };

        // assign Student role by default
        var studentRole = await _roleRepository.GetByNameAsync("Student");
        if (studentRole != null)
        {
            var userRole = new UserRole
            {
                UserId = user.Id,
                RoleId = studentRole.Id
            };

            user.UserRoles.Add(userRole);
        }

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        return new RegisterUserResponse
        {
            UserId = user.Id,
            Email = user.Email,
            Message = "User created successfully"
        };
    }
}
