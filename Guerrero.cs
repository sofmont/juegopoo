using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoRpgIdkMan
{
    public class Guerrero : Personaje
    {
        public Guerrero() : base("Guerrero", 300, 25, 30)
        {
        }
        public override int AtqEspecial()
        {
            return Ataque * 3;
        }
    }

}
