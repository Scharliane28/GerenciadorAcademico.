using GerenciadorAcademico.Models;

namespace GerenciadorAcademico_
{
  
    
    
        public class Professor
        {
            public int Id { get; set; }
            public string Nome { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public List<Projeto> Projetos { get; set; } = [];
        }
    }

