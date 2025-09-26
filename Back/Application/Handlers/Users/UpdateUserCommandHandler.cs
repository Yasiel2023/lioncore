using Application.Commands.Users;
using Application.Common.Interfaces;
using Application.Common.Mappings;
using Application.DTOs;
using AutoMapper;
using Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Handlers.Users;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateUserCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.User.Id && !u.IsDeleted, cancellationToken);

        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {request.User.Id} not found");
        }

        // Verificar si el email ya existe en otro usuario
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.Value == request.User.Email && u.Id != request.User.Id, cancellationToken);

        if (existingUser != null)
        {
            throw new InvalidOperationException("User with this email already exists");
        }

        user.FirstName = request.User.FirstName;
        user.LastName = request.User.LastName;
        user.Email = new Email(request.User.Email);
        user.IsActive = request.User.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserDto>(user);
    }
}

