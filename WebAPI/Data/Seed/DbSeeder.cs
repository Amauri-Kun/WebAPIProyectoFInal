
using WebAPI.Models;

namespace WebAPI.Data.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(WebAPIDbContext context)
    {
        if (context.Usuarios.Any())
        {
            return;
        }

        // Usuario de prueba
        var usuario = new Usuario
        {
            FirebaseUid = "DEV-USER-001",
            Nombre = "Usuario de prueba",
            Correo = "prueba@moneytrack.local",
            FechaRegistro = DateTime.UtcNow
        };

        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();

        // Categorías
        var categorias = new List<Categoria>
        {
            new()
            {
                Nombre = "Alimentación",
                Tipo = "Gasto",
                Descripcion = "Comida y supermercado",
                Activa = true,
                IdUsuario = usuario.IdUsuario
            },
            new()
            {
                Nombre = "Transporte",
                Tipo = "Gasto",
                Descripcion = "Gasolina, uber, bus",
                Activa = true,
                IdUsuario = usuario.IdUsuario
            },
            new()
            {
                Nombre = "Salario",
                Tipo = "Ingreso",
                Descripcion = "Ingreso laboral",
                Activa = true,
                IdUsuario = usuario.IdUsuario
            },
            new()
            {
                Nombre = "Entretenimiento",
                Tipo = "Gasto",
                Descripcion = "Ocio y suscripciones",
                Activa = true,
                IdUsuario = usuario.IdUsuario
            }
        };

        context.Categorias.AddRange(categorias);
        await context.SaveChangesAsync();

        // Cuentas
        var cuentas = new List<Cuenta>
        {
            new()
            {
                Nombre = "Efectivo",
                TipoCuenta = "Efectivo",
                SaldoInicial = 500m,
                IdUsuario = usuario.IdUsuario
            },
            new()
            {
                Nombre = "Cuenta Bancaria",
                TipoCuenta = "Banco",
                SaldoInicial = 5000m,
                IdUsuario = usuario.IdUsuario
            }
        };

        context.Cuentas.AddRange(cuentas);
        await context.SaveChangesAsync();

        var ahora = DateTime.Now;

        // Movimientos
        var movimientos = new List<Movimiento>
        {
            new()
            {
                IdCategoria = categorias[2].IdCategoria,
                IdCuenta = cuentas[1].IdCuenta,
                Descripcion = "Pago quincenal",
                Monto = 8000m,
                Fecha = new DateTime(ahora.Year, ahora.Month, 1),
                Tipo = "Ingreso"
            },
            new()
            {
                IdCategoria = categorias[0].IdCategoria,
                IdCuenta = cuentas[0].IdCuenta,
                Descripcion = "Supermercado semanal",
                Monto = 850m,
                Fecha = new DateTime(ahora.Year, ahora.Month, 5),
                Tipo = "Gasto"
            },
            new()
            {
                IdCategoria = categorias[1].IdCategoria,
                IdCuenta = cuentas[1].IdCuenta,
                Descripcion = "Gasolina",
                Monto = 600m,
                Fecha = new DateTime(ahora.Year, ahora.Month, 8),
                Tipo = "Gasto"
            },
            new()
            {
                IdCategoria = categorias[3].IdCategoria,
                IdCuenta = cuentas[1].IdCuenta,
                Descripcion = "Streaming",
                Monto = 199m,
                Fecha = new DateTime(ahora.Year, ahora.Month, 10),
                Tipo = "Gasto"
            }
        };

        context.Movimientos.AddRange(movimientos);

        // Presupuestos
        var presupuestos = new List<Presupuesto>
        {
            new()
            {
                IdCategoria = categorias[0].IdCategoria,
                IdUsuario = usuario.IdUsuario,
                Limite = 3000m,
                Mes = ahora.Month,
                Anio = ahora.Year
            },
            new()
            {
                IdCategoria = categorias[1].IdCategoria,
                IdUsuario = usuario.IdUsuario,
                Limite = 1500m,
                Mes = ahora.Month,
                Anio = ahora.Year
            },
            new()
            {
                IdCategoria = categorias[3].IdCategoria,
                IdUsuario = usuario.IdUsuario,
                Limite = 500m,
                Mes = ahora.Month,
                Anio = ahora.Year
            }
        };

        context.Presupuestos.AddRange(presupuestos);

        await context.SaveChangesAsync();
    }
}
