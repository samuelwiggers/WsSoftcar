using System.ComponentModel.DataAnnotations;

namespace WsSoftcar.Model
{
    public class Cliente
    {
        [Key]
        public Guid Id { get; set; }

        [StringLength(100
            ,MinimumLength = 4
            ,ErrorMessage = "Nome precisa ter entre 4 até 100 caracteres")]
        public string Nome { get; set; }

        [Display(Name = "Razão")]
        public string Razao { get; set; }

        [StringLength(20
            , MinimumLength = 10
            , ErrorMessage = "Telefone precisa ter entre 10 até 20 caracteres")]
        public string Telefone { get; set; }

        [EmailAddress(ErrorMessage = "E-mail inválido")]
        [Display(Name = "E-mail")]
        public string Email { get; set; }

        public Status Status { get; set; } = Status.Ativo;

    }
}
