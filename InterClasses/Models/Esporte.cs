using System.ComponentModel.DataAnnotations;

namespace InterClasses.Models
{
    public class Esporte
    {
        public int EsporteId { get; set; }

        // Torna o campo Nome Obrigatório
        [Required(ErrorMessage = "O nome do Esporte é Obrigatório.")]
        [MaxLength(50, ErrorMessage = "O nome do Esporte pode ter, no máximo, 50 caracteres.")]
        [Display(Name = "Nome do Esporte")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "Informa a quantidade máxima de jogadores por Time")]
        [Range(1, 25, ErrorMessage = "A quantidade de jogadores deve estar entre 1 e 25.")]
        [Display(Name = "Quantidade de Jogadores")]
        public int QtdJogadores { get; set; }
    }
}