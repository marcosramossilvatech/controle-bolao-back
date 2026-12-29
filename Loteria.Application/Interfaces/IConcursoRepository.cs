using Loteria.Domain.Entities;

namespace Loteria.Application.Interfaces;

public interface IConcursoRepository
{
    Task<IEnumerable<Concurso>> GetAllAsync();
    Task<Concurso?> GetByIdAsync(int id);
    Task<Concurso?> GetByNumeroAsync(string numero);
    Task<Concurso> CreateAsync(Concurso concurso);
    Task UpdateAsync(Concurso concurso);
    Task DeleteAsync(int id);
    Task<IEnumerable<Aposta>> GetApostasByConcursoIdAsync(int concursoId);

    /// <summary>Grava as apostas (e o concurso, se for novo) em uma única transação.</summary>
    Task SalvarComApostasAsync(Concurso concurso, IReadOnlyCollection<Aposta> apostas);
}
