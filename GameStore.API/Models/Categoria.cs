using System.ComponentModel.DataAnnotations;

namespace GameStore.API.Models
{
    public class Categoria
    {
        [Key]
        public int IdCategoria { get; set; }

        public string? Nombre { get; set; }
    }
}