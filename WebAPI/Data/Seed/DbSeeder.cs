
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;

namespace WebAPI.Data.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(WebAPIDbContext context)
    {
        const string firebaseUid = "DEV-USER-001";

        // Verificar si ya existe el usuario de prueba.
        var usuario = await context.Usuarios
            .FirstOrDefaultAsync(u => u.FirebaseUid == firebaseUid);

        if (usuario != null)
        {
            return;
        }

        // Usuario de prueba
        usuario = new Usuario
        {
            FirebaseUid = firebaseUid,
            Nombre = "Usuario de prueba",
            Email = "prueba@moneytrack.local",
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
                FirebaseUid = firebaseUid
            },
            new()
            {
                Nombre = "Transporte",
                Tipo = "Gasto",
                Descripcion = "Gasolina, Uber y autobús",
                Activa = true,
                FirebaseUid = firebaseUid
            },
            new()
            {
                Nombre = "Salario",
                Tipo = "Ingreso",
                Descripcion = "Ingreso laboral",
                Activa = true,
                FirebaseUid = firebaseUid
            },
            new()
            {
                Nombre = "Entretenimiento",
                Tipo = "Gasto",
                Descripcion = "Ocio y suscripciones",
                Activa = true,
                FirebaseUid = firebaseUid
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
                FirebaseUid = firebaseUid
            },
            new()
            {
                Nombre = "Cuenta Bancaria",
                TipoCuenta = "Banco",
                SaldoInicial = 5000m,
                FirebaseUid = firebaseUid
            }
        };

        context.Cuentas.AddRange(cuentas);
        await context.SaveChangesAsync();

        // Fecha actual
        var ahora = DateTime.Now;

        // Movimientos
        var movimientos = new List<Movimiento>
        {
            new()
            {
                IdCategoria = categorias[2].IdCategoria,
                IdCuenta = cuentas[1].IdCuenta,
                FirebaseUid = firebaseUid,
                Descripcion = "Pago quincenal",
                Monto = 8000m,
                Fecha = new DateTime(ahora.Year, ahora.Month, 1),
                Tipo = "Ingreso"
            },
            new()
            {
                IdCategoria = categorias[0].IdCategoria,
                IdCuenta = cuentas[0].IdCuenta,
                FirebaseUid = firebaseUid,
                Descripcion = "Supermercado semanal",
                Monto = 850m,
                Fecha = new DateTime(ahora.Year, ahora.Month, 5),
                Tipo = "Gasto"
            },
            new()
            {
                IdCategoria = categorias[1].IdCategoria,
                IdCuenta = cuentas[1].IdCuenta,
                FirebaseUid = firebaseUid,
                Descripcion = "Gasolina",
                Monto = 600m,
                Fecha = new DateTime(ahora.Year, ahora.Month, 8),
                Tipo = "Gasto"
            },
            new()
            {
                IdCategoria = categorias[3].IdCategoria,
                IdCuenta = cuentas[1].IdCuenta,
                FirebaseUid = firebaseUid,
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
                FirebaseUid = firebaseUid,
                Limite = 3000m,
                Mes = ahora.Month,
                Anio = ahora.Year
            },
            new()
            {
                IdCategoria = categorias[1].IdCategoria,
                FirebaseUid = firebaseUid,
                Limite = 1500m,
                Mes = ahora.Month,
                Anio = ahora.Year
            },
            new()
            {
                IdCategoria = categorias[3].IdCategoria,
                FirebaseUid = firebaseUid,
                Limite = 500m,
                Mes = ahora.Month,
                Anio = ahora.Year
            }
        };

        context.Presupuestos.AddRange(presupuestos);

        // Guardar movimientos y presupuestos
        await context.SaveChangesAsync();
    }
}
