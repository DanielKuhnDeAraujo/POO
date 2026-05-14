using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Cobra : Animal
    {
        public Cobra(string nome, Image foto, float idade)
        {

            this.Nome = nome;
            this.Foto = foto;
            this.Idade = idade;
            Especie = "Cobra-dragão";
            ExpecVida = "8 a 10 anos ou mais";
            Descricao = "É uma pequena espécie de serpente semi-fossorial não venenosa pertencente ao gênero monotípico Xenodermus.";
            setSom("Sibilo");
        }
    }
}
