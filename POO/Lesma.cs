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
        
        public Lesma(string nome , Image foto , int idade ) 
        {
           this.Nome = nome;
           this.Foto = foto; 
           this.Idade = idade;
        }
        public override string getSom()
        {
            return "Lesmas não fazem som";
        }
    }
}
