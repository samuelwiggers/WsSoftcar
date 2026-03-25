using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace WsSoftcar.Model
{
    public class Carro
    {
        [Key]
        public Guid Id { get; set; }

        [StringLength(100)]
        public string Titulo { get; set; }

        [StringLength(100)]
        public string Modelo { get; set; }

        [StringLength(17,
            MinimumLength = 17,
            ErrorMessage = "Chassi precisa ter 17 caracteres")]
        public string Chassi { get; set; }

        []
        public string Cor { get; set; }
    }
}
