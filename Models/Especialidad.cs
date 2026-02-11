using System.ComponentModel.DataAnnotations.Schema;

namespace MvcProceduresEF.Models
{
    [NotMapped]
    public class Especialidad
    {
        public string Nombre { get; set; }
    }
}