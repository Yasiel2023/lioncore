using Application.DTOs;
using MediatR;

namespace Application.Commands.Users;

public record CreateUserCommand(CreateUserDto User) : IRequest<UserDto>;

