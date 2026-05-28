using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoRpgIdkMan
{
    public class Arquero : Personaje
    {
        public Arquero() : base("Arquero", 220, 20, 75)
        {
        }
        public override int AtqEspecial()
        {
            return Ataque * 4;
        }
    }
}
