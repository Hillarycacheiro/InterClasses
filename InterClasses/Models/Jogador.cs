using System.ComponentModel.DataAnnotations;

namespace InterClasses.Models
{
    public class Jogador
    {
        public int JoagadorId { get; set; }

        [Required(ErrorMessage = "O campo nome do Jogador é Obrigatório.")]
        [MaxLength(50, ErrorMessage = "O nome do Jogador pode ter, no máximo, 50 caracteres.")]
        [Display(Name = "Nome do Jogador")]
        public string? Nome { get; set; }

        [Required(ErrorMessage = "O campo Número do Jogador é Obrigatório.")]
        [Range(1, 99, ErrorMessage = "O Número do Jogador deve estar entre 1 e 99.")]
        [Display(Name = "Número do Jogador")]
        public int Numero { get; set; }

        [Display(Name = "Posição do Jogador")]
        public string? Posicao { get; set; }


        // Relacionamento Jogador X Time
        [Display(Name = "Time")]
        public int TimeId { get; set; }
        public Time? Time { get; set; }
    }
}