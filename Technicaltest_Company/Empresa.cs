using System;
using System.ComponentModel.DataAnnotations;

namespace Technicaltest_Company
{
    public class Empresa
    {
        [Key]
        public int EmpresaID { get; set; }

        [Required]
        [MaxLength(200)]
        public string Nombre { get; set; }

        [Required]
        public int Codigo { get; set; }

        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Ciudad { get; set; }
        public string Departamento { get; set; }
        public string Pais { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
