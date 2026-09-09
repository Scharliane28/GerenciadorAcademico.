using GerenciadorAcademico.Models;
using GerenciadorAcademico.Repositories;
using GerenciadorAcademico.ViewModels;
using GerenciadorAcademico_;

namespace GerenciadorAcademico.Services
{
    public class ProjetoService : IProjetoService
    {
        private readonly IProjetoRepository _projetoRepository;
        private readonly IProfessorRepository _professorRepository;

        public ProjetoService(
            IProjetoRepository projetoRepository,
            IProfessorRepository professorRepository)
        {
            _projetoRepository = projetoRepository;
            _professorRepository = professorRepository;
        }

        public async Task<List<Professor>> ListarProfessoresAsync()
        {
            return await _professorRepository.ListarAsync();
        }

        public async Task<List<Projeto>> ListarAsync()
        {
            var projetos = await _projetoRepository.ListarAsync();

            return await VincularProfessoresAsync(projetos);
        }

        public async Task<List<Projeto>> PesquisarPorTituloAsync(string? titulo)
        {
            var projetos = await ListarAsync();

            if (string.IsNullOrWhiteSpace(titulo))
                return projetos;

            return projetos
                .Where(projeto =>
                    projeto.Titulo.Contains(
                        titulo,
                        StringComparison.CurrentCultureIgnoreCase
                    )
                )
                .ToList();
        }

        public List<Projeto> Ordenar(
            IEnumerable<Projeto> projetos,
            string? ordenarPor)
        {
            return ordenarPor?.ToLowerInvariant() switch
            {
                "titulo" => projetos
                    .OrderBy(projeto => projeto.Titulo)
                    .ToList(),

                "cargahoraria" => projetos
                    .OrderBy(projeto => projeto.CargaHoraria)
                    .ToList(),

                _ => projetos.ToList()
            };
        }

        public async Task<Projeto?> ObterPorIdAsync(int id)
        {
            var projeto =
                await _projetoRepository.ObterPorIdAsync(id);

            if (projeto is not null)
            {
                projeto.Professor =
                    await _professorRepository
                        .ObterPorIdAsync(projeto.ProfessorId);
            }

            return projeto;
        }

        public async Task AdicionarAsync(NovoProjetoViewModel model)
        {
            var professor =
                await _professorRepository
                    .ObterPorIdAsync(model.ProfessorId);

            if (professor is null)
            {
                throw new InvalidOperationException(
                    "O professor selecionado não existe."
                );
            }

            var projeto = new Projeto
            {
                Titulo = model.Titulo,
                Descricao = model.Descricao,
                CargaHoraria = model.CargaHoraria,
                ProfessorId = model.ProfessorId
            };

            await _projetoRepository.AdicionarAsync(projeto);
        }

        public async Task<bool> AtualizarAsync(
            EditarProjetoViewModel model)
        {
            var professor =
                await _professorRepository
                    .ObterPorIdAsync(model.ProfessorId);

            if (professor is null)
                return false;

            var projeto = new Projeto
            {
                Id = model.Id,
                Titulo = model.Titulo,
                Descricao = model.Descricao,
                CargaHoraria = model.CargaHoraria,
                ProfessorId = model.ProfessorId
            };

            return await _projetoRepository
                .AtualizarAsync(projeto);
        }

        public Task<bool> RemoverAsync(int id)
        {
            return _projetoRepository.RemoverAsync(id);
        }

        private async Task<List<Projeto>> VincularProfessoresAsync(
            List<Projeto> projetos)
        {
            var professores =
                await _professorRepository.ListarAsync();

            var professoresPorId =
                professores.ToDictionary(
                    professor => professor.Id
                );

            foreach (var projeto in projetos)
            {
                projeto.Professor =
                    professoresPorId.GetValueOrDefault(
                        projeto.ProfessorId
                    );
            }

            return projetos;
        }
    }
}