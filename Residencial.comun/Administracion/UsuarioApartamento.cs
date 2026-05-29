using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Residencial.comun.Administracion
{
    public class UsuarioApartamento
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;
        public int ApartamentoId { get; set; }
        public Apartamento Apartamento { get; set; } = null!;
    }
}
