using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Lesma : Animal
    {
        
        public Lesma(string nome , Image foto , float idade ) 
        {

            this.Nome = nome;
            this.Foto = foto; 
            this.Idade = idade;
            Especie = "Lesma";
            ExpecVida = "1 a 3 anos";
            Descricao = "Gastrópodes com concha encontrados em uma ampla variedade de habitats";
        }
        public override string getSom()
        {
            return "Lesmas não fazem som";
        }
    }
}
