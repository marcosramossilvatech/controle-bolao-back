using Loteria.Domain.Entities;

namespace Loteria.Application.Interfaces;

public interface IUsuarioRepository
{
    Task<IReadOnlyList<Usuario>> GetAllAsync();
    Task<Usuario?> GetByIdAsync(int id);
    Task<Usuario?> GetByLoginAsync(string login);
    Task CreateAsync(Usuario usuario);
    Task UpdateAsync(Usuario usuario);
    Task DeleteAsync(Usuario usuario);
}
