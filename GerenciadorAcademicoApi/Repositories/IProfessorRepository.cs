// Repositories/IProfessorRepository.cs
using GerenciadorAcademicoApi.Models;

namespace GerenciadorAcademicoApi.Repositories
{
    public interface IProfessorRepository
    {
        Task<List<Professor>> ListarAsync();
        Task<Professor?> ObterPorIdAsync(int id);
    }
}