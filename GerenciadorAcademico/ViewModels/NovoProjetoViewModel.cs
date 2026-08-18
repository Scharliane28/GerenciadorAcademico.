using System.ComponentModel.DataAnnotations;

namespace GerenciadorAcademico.ViewModels
{
    public class NovoProjetoViewModel
    {
        public string Titulo { get; set; } = string.Empty;
        [Display(Name = "Descrição")]
        [Required(ErrorMessage = "Informe a descrição do projeto.")]
        [MinLength(20, ErrorMessage = "A descrição deve ter pelo menos 20 caracteres.")]
        public string Descricao { get; set; } = string.Empty;
        public int CargaHoraria { get; set; }
    }
}

