using MentoraAI.Domain.Entities;
using MentoraAI.Domain.Interfaces;
using MentoraAI.Application.DTOs;

namespace MentoraAI.Application.UseCases
{
    public class RegisterUserUseCase
    {
        private readonly IUserRepository _userRepository;

        public RegisterUserUseCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task ExecuteAsync(RegisterUserDto dto)
        {
            var user = new User(dto.Name, dto.Email);

            await _userRepository.AddAsync(user);
        }
    }
}
