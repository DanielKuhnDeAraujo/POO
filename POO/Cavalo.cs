using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO
{
    internal class Cavalo : Animal
    {
        public Cavalo(string nome, Image foto, float idade)
        {

            this.Nome = nome;
            this.Foto = foto;
            this.Idade = idade;
            Especie = "Cavalo";
            ExpecVida = "25 a 30 anos";
            Descricao = "Mamífero que anda sobre quatro patas e têm cascos. Muito usados como montaria.";
            setSom("Relincho");
        }
    }
}
