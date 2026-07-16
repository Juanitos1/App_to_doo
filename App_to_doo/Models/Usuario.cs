namespace App_to_do.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string usr { get; set; } = string.Empty;
        public string pwd { get; set; } = string.Empty;
        public string Cargo { get; set; } = "Usuario";
    }
}
