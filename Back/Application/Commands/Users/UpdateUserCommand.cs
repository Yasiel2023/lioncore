using Application.DTOs;
using MediatR;

namespace Application.Commands.Users;

public record UpdateUserCommand(UpdateUserDto User) : IRequest<UserDto>;

