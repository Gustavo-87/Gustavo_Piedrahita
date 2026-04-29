using GustavoPiedrahita.Data;
using GustavoPiedrahita.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Datos iniciales
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.Librerias.Any())
    {
        db.Librerias.Add(new Libreria
        {
            Nombre = "Librería Central",
            Direccion = "Calle 10 #20-30",
            Ciudad = "Medellín"
        });

        db.SaveChanges();
    }
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Redirect("/swagger"));

// GET todos los libros con librería (SIN ciclo)
app.MapGet("/libros", async (AppDbContext db) =>
{
    return await db.Libros
        .Include(l => l.Libreria)
        .Select(l => new
        {
            l.Id,
            l.Nombre,
            l.Tipo,
            l.Genero,
            Libreria = new
            {
                l.Libreria.Id,
                l.Libreria.Nombre,
                l.Libreria.Direccion,
                l.Libreria.Ciudad
            }
        })
        .ToListAsync();
});

// GET libro por id
app.MapGet("/libros/{id}", async (int id, AppDbContext db) =>
{
    var libro = await db.Libros
        .Include(l => l.Libreria)
        .Where(l => l.Id == id)
        .Select(l => new
        {
            l.Id,
            l.Nombre,
            l.Tipo,
            l.Genero,
            Libreria = new
            {
                l.Libreria.Id,
                l.Libreria.Nombre,
                l.Libreria.Direccion,
                l.Libreria.Ciudad
            }
        })
        .FirstOrDefaultAsync();

    return libro is not null ? Results.Ok(libro) : Results.NotFound();
});

// POST crear libro
app.MapPost("/libros", async (Libro libro, AppDbContext db) =>
{
    var existe = await db.Librerias.AnyAsync(l => l.Id == libro.LibreriaId);

    if (!existe)
        return Results.BadRequest("La librería no existe");

    db.Libros.Add(libro);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        libro.Id,
        libro.LibreriaId,
        libro.Nombre,
        libro.Tipo,
        libro.Genero
    });
});

// PUT actualizar libro
app.MapPut("/libros/{id}", async (int id, Libro libro, AppDbContext db) =>
{
    if (id != libro.Id)
        return Results.BadRequest();

    db.Entry(libro).State = EntityState.Modified;
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        libro.Id,
        libro.LibreriaId,
        libro.Nombre,
        libro.Tipo,
        libro.Genero
    });
});

// DELETE eliminar libro
app.MapDelete("/libros/{id}", async (int id, AppDbContext db) =>
{
    var libro = await db.Libros.FindAsync(id);

    if (libro is null)
        return Results.NotFound();

    db.Libros.Remove(libro);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        libro.Id,
        libro.LibreriaId,
        libro.Nombre,
        libro.Tipo,
        libro.Genero
    });
});

// GET buscar por género
app.MapGet("/libros/genero/{genero}", async (string genero, AppDbContext db) =>
{
    return await db.Libros
        .Include(l => l.Libreria)
        .Where(l => l.Genero.ToLower() == genero.ToLower())
        .Select(l => new
        {
            l.Id,
            l.Nombre,
            l.Tipo,
            l.Genero,
            Libreria = new
            {
                l.Libreria.Id,
                l.Libreria.Nombre,
                l.Libreria.Direccion,
                l.Libreria.Ciudad
            }
        })
        .ToListAsync();
});

// GET solo libros físicos
app.MapGet("/libros/fisicos", async (AppDbContext db) =>
{
    return await db.Libros
        .Include(l => l.Libreria)
        .Where(l => l.Tipo.ToLower() == "fisico")
        .Select(l => new
        {
            l.Id,
            l.Nombre,
            l.Tipo,
            l.Genero,
            Libreria = new
            {
                l.Libreria.Id,
                l.Libreria.Nombre,
                l.Libreria.Direccion,
                l.Libreria.Ciudad
            }
        })
        .ToListAsync();
});

// GET ordenar por nombre
app.MapGet("/libros/ordenados", async (AppDbContext db) =>
{
    return await db.Libros
        .Include(l => l.Libreria)
        .OrderBy(l => l.Nombre)
        .Select(l => new
        {
            l.Id,
            l.Nombre,
            l.Tipo,
            l.Genero,
            Libreria = new
            {
                l.Libreria.Id,
                l.Libreria.Nombre,
                l.Libreria.Direccion,
                l.Libreria.Ciudad
            }
        })
        .ToListAsync();
});

app.Run();