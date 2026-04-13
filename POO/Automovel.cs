using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Automovel
    {
        //visibilidade privite, public, protected, internal
            //public - pode ser acessado por qualquer classe
            //private só pode ser acessado pela própria classe
            //protected - só acessada pela própria classe e pela classe derivadas
            //internal - só pode ser acessada pelo mesmo assembly
        
        //metodo de acesso
        //public void SetMarca (string x)
        //{
        //    Marca = x;
        //}
        //public string GetMarca() { return Marca; }
        public string Marca {  get; set; }
        //criar um construtor
        public Automovel()
        {

        }
    }
}
