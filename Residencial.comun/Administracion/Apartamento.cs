using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Residencial.comun.Administracion
{
    public class Apartamento
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public string Torre { get; set; } = string.Empty;
        public int Piso { get; set; }
        public decimal AreaM2 { get; set; }
        public string Estado { get; set; } = "Disponible";
        public ICollection<UsuarioApartamento> UsuarioApartamentos { get; set; } = new List<UsuarioApartamento>();
    }
}
