using Loteria.Application.Interfaces;
using Loteria.Domain.Entities;
using Loteria.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Loteria.Infrastructure.Repositories;

public class UsuarioRepository(AppDbContext context) : IUsuarioRepository
{
    public async Task<IReadOnlyList<Usuario>> GetAllAsync() =>
        await context.Usuarios.OrderBy(u => u.Login).ToListAsync();

    public async Task<Usuario?> GetByIdAsync(int id) => await context.Usuarios.FindAsync(id);

    public async Task<Usuario?> GetByLoginAsync(string login) =>
        await context.Usuarios.FirstOrDefaultAsync(u => u.Login == login);

    public async Task CreateAsync(Usuario usuario)
    {
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Usuario usuario)
    {
        context.Usuarios.Update(usuario);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Usuario usuario)
    {
        context.Usuarios.Remove(usuario);
        await context.SaveChangesAsync();
    }
}
