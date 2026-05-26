using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MVC_Biblioteca.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string Matricula { get; set; } = null!;

        public bool Active { get; set; }

        [Required]
        [StringLength(70)]
        public string Name { get; set; } = null!;

        [Required]
        [StringLength(70)]
        public string Email { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string Password { get; set; } = null!;

        [Required]
        [StringLength(11)]
        public string CPF { get; set; } = null!;

        public bool TipoBib { get; set; }

        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}