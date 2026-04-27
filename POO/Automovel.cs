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
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Velocidade { get; set; }
        public int Ano { get; set; }
        public string Imagem { get; set; }
        //public void SetMarca(string x)
        //{
        //    Marca = x;
        //}
        //public string GetMarca() { return Marca; }

        ////criar um construtor
        //public Automovel()
        //{

        //}
    }
}
