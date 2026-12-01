using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.DTOs.Auth;
using WebAPI.Models;
using WebAPI.Services.Interfaces;

namespace WebAPI.Services;

public class AuthService : IAuthService
{
    private readonly WebAPIDbContext _context;

    public AuthService(WebAPIDbContext context)
    {
        _context = context;
    }

    public async Task<UsuarioResponseDto> LoginOrRegisterAsync(GoogleAuthDto dto)
    {
        var firebaseUid = dto.FirebaseUid.Trim();
        var email = dto.Email.Trim();
        var nombre = dto.Nombre.Trim();
        var fotoUrl = string.IsNullOrWhiteSpace(dto.FotoUrl) ? null : dto.FotoUrl.Trim();

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.FirebaseUid == firebaseUid);

            if (usuario is null)
            {
                usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (usuario is not null && usuario.FirebaseUid != firebaseUid)
                {
                    throw new InvalidOperationException(
                        "Ya existe un usuario con ese correo electrónico asociado a otra cuenta de Google.");
                }
            }

            if (usuario is null)
            {
                usuario = new Usuario
                {
                    FirebaseUid = firebaseUid,
                    Nombre = nombre,
                    Email = email,
                    FotoUrl = fotoUrl,
                    FechaRegistro = DateTime.UtcNow
                };

                _context.Usuarios.Add(usuario);

                _context.Cuentas.AddRange(
                    new Cuenta
                    {
                        Nombre = "Efectivo",
                        TipoCuenta = "Efectivo",
                        SaldoInicial = 0m,
                        FirebaseUid = firebaseUid
                    },
                    new Cuenta
                    {
                        Nombre = "Banco",
                        TipoCuenta = "Banco",
                        SaldoInicial = 0m,
                        FirebaseUid = firebaseUid
                    });

                _context.Categorias.AddRange(
                    new Categoria
                    {
                        Nombre = "Alimentación",
                        Tipo = "Gasto",
                        Descripcion = "Comida y supermercado",
                        Activa = true,
                        FirebaseUid = firebaseUid
                    },
                    new Categoria
                    {
                        Nombre = "Transporte",
                        Tipo = "Gasto",
                        Descripcion = "Gasolina, Uber y autobús",
                        Activa = true,
                        FirebaseUid = firebaseUid
                    },
                    new Categoria
                    {
                        Nombre = "Salario",
                        Tipo = "Ingreso",
                        Descripcion = "Ingreso laboral",
                        Activa = true,
                        FirebaseUid = firebaseUid
                    },
                    new Categoria
                    {
                        Nombre = "Entretenimiento",
                        Tipo = "Gasto",
                        Descripcion = "Ocio y suscripciones",
                        Activa = true,
                        FirebaseUid = firebaseUid
                    });
            }
            else
            {
                usuario.Nombre = nombre;
                usuario.FotoUrl = fotoUrl;
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return MapToResponse(usuario);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static UsuarioResponseDto MapToResponse(Usuario entity) => new()
    {
        FirebaseUid = entity.FirebaseUid,
        Nombre = entity.Nombre,
        Email = entity.Email,
        FotoUrl = entity.FotoUrl,
        FechaRegistro = entity.FechaRegistro
    };
}
