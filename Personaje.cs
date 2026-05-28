using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoRpgIdkMan
{
    public class Personaje
    {
        public string Nombre { get; set; }
        public int Vida { get; set; }
        public int Ataque { get; set; }
        public int Critico { get; set; }
        public bool EstaVivo { get; set; } = true;
        public Personaje(string nombre, int vida, int ataque, int critico)
        {
            Nombre = nombre;
            Vida = vida;
            Ataque = ataque;
            Critico = critico;
        }
        public virtual int Atacar()
        {
            return Ataque;
        }
        public virtual int AtqEspecial()
        {
            return Ataque;
        }
    }
}
