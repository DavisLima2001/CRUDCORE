using System.ComponentModel.DataAnnotations;

namespace CRUDCORE.Models
{
    public class ContactoModel
    {
        public int IdContacto { get; set; }

        [Required(ErrorMessage = "El Compo del Nombre es Obligatorio")]
        public string? Nombre { get; set; }
        [Required(ErrorMessage = "El Compo del Telefono es Obligatorio")]
        public string? Telefono { get; set; }
        [Required(ErrorMessage = "El Compo del Correo es Obligatorio")]
        public string? Correo  { get; set; }
    }
}
