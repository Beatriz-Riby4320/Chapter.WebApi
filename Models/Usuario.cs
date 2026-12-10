using System.ComponentModel.DataAnnotations;

namespace Chapter.WebApi.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(255)]
        public string Email { get; set; }

        [Required, StringLength(120)]
        public string Senha { get; set; }
    }
}