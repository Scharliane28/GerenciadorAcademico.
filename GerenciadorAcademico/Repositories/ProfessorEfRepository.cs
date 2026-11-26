using GerenciadorAcademicoApi.Data;

using GerenciadorAcademicoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorAcademicoApi.Repositories
{
    public class ProfessorEfRepository : IProfessorRepository
    {
        private readonly AcademicoDbContext _context;

        public ProfessorEfRepository(AcademicoDbContext context)
        {
            _context = context;
        }

        public async Task<List<Professor>> ListarAsync()
        {
            return await _context.Professores
                .AsNoTracking()
                .OrderBy(professor => professor.Nome)
                .ToListAsync();
        }

        public async Task<Professor?> ObterPorIdAsync(int id)
        {
            return await _context.Professores
                .AsNoTracking()
                .FirstOrDefaultAsync(professor => professor.Id == id);
        }
    }
}