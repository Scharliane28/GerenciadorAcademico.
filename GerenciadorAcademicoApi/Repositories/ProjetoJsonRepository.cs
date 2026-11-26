using GerenciadorAcademicoApi.Models;

namespace GerenciadorAcademicoApi.Repositories
{
    public class ProjetoJsonRepository : IProjetoRepository
    {
        private const string NomeArquivo = "projetos.json";
        private readonly JsonFileStore _arquivo;

        public ProjetoJsonRepository(JsonFileStore arquivo)
        {
            _arquivo = arquivo;
        }

        public Task<List<Projeto>> ListarAsync()
        {
            return _arquivo.LerAsync<Projeto>(NomeArquivo);
        }

        public async Task<Projeto?> ObterPorIdAsync(int id)
        {
            var projetos = await _arquivo.LerAsync<Projeto>(NomeArquivo);

            return projetos.FirstOrDefault(p => p.Id == id);
        }

        public async Task AdicionarAsync(Projeto projeto)
        {
            await _arquivo.AlterarAsync<Projeto, bool>(
                NomeArquivo,
                projetos =>
                {
                    projeto.Id = projetos.Count > 0
                        ? projetos.Max(p => p.Id) + 1
                        : 1;

                    projetos.Add(projeto);

                    return true;
                }
            );
        }

        public Task<bool> AtualizarAsync(Projeto projeto)
        {
            return _arquivo.AlterarAsync<Projeto, bool>(
                NomeArquivo,
                projetos =>
                {
                    var existente = projetos.FirstOrDefault(
                        p => p.Id == projeto.Id
                    );

                    if (existente == null)
                    {
                        return false;
                    }

                    existente.Titulo = projeto.Titulo;
                    existente.Descricao = projeto.Descricao;
                    existente.CargaHoraria = projeto.CargaHoraria;
                    existente.ProfessorId = projeto.ProfessorId;

                    return true;
                }
            );
        }

        public Task<bool> RemoverAsync(int id)
        {
            return _arquivo.AlterarAsync<Projeto, bool>(
                NomeArquivo,
                projetos =>
                {
                    return projetos.RemoveAll(
                        p => p.Id == id
                    ) > 0;
                }
            );
        }
    }
}