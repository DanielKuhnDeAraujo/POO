using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
namespace POO
{
    internal class ApresentacaoForm: Form
    {
        Label titulo01 = new Label();
        Label titulo02 = new Label();
        Automovel obj01 =new Automovel();
        // CONSTRUTOR
        public ApresentacaoForm ()
        {
            this.Text = string.Empty;
            this.Size = new Size(500,500);
            titulo01.Text = "Bem vindo á Apresentação de elementos em classe";
            titulo01.Font = new Font("Arial",16);
            titulo01.AutoSize = true;//ajustar no tamanho
            titulo01.Location = new Point(100, 100);
            //adcionar a MARCA
            obj01.Marca = "Ford";
            titulo02.Text = obj01.Marca;
            titulo02.Location = new Point(0105, 105);
            //fazer o elemento exibir no form
            Control[] elementos = { titulo01, titulo02 };
            this.Controls.AddRange(elementos);  
            //this.Controls.Add(titulo01);
            //this.Controls.Add(titulo02);
        }
    }
}
