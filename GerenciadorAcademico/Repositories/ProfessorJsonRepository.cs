using GerenciadorAcademico.Models;
using GerenciadorAcademico_;

namespace GerenciadorAcademico.Repositories
{
    public class ProfessorJsonRepository : IProfessorRepository
    {
        private const string NomeArquivo = "professores.json";
        private readonly JsonFileStore _arquivo;

        public ProfessorJsonRepository(JsonFileStore arquivo)
        {
            _arquivo = arquivo;
        }

        public Task<List<Professor>> ListarAsync()
        {
            return _arquivo.LerAsync<Professor>(NomeArquivo);
        }

        public async Task<Professor?> ObterPorIdAsync(int id)
        {
            var professores = await ListarAsync();

            return professores.FirstOrDefault(
                professor => professor.Id == id
            );
        }
    }
}