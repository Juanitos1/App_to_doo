using System.ComponentModel.DataAnnotations;

namespace App_to_do.Models
{
    public class UsuarioViewModel
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string usr { get; set; } = string.Empty;

        [Required]
        public string pwd { get; set; } = string.Empty;

        [Required]
        public string Cargo { get; set; } = "Usuario";
    }
}
