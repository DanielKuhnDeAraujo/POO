using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    
    internal class Animal
    {
        public string Especie {get;set;}
        public float Idade { get;set;}
        public string ExpecVida { get; set; }
        public Image Foto { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        private string Som;
        public virtual string getSom()
        {
            return Som;
        }
        public void setSom(string som)
        {
            Som = som;
        }


    }
}
