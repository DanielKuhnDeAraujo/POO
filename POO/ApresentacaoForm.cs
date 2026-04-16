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
        //Objeto 
        Button btobj01 = new Button();
        // CONSTRUTOR
        public ApresentacaoForm ()
        {
            this.Text = string.Empty;
            this.Size = new Size(500,500);


            titulo01.Text = "Bem vindo á Apresentação de elementos em classe";
            titulo01.Font = new Font("Arial",16);
            titulo01.AutoSize = true;//ajustar no tamanho
            titulo01.Location = new Point(100, 100);

            btobj01.Text = " Clicar ";
            btobj01.Location = new Point(100, 200);
            btobj01.Click += clicar;
            //adcionar a MARCA
            obj01.Marca = "Ford";
            titulo02.Text = obj01.Marca;
            titulo02.Font = new Font("Arial", 16);
            titulo02.Location = new Point(50, 50);
            //fazer o elemento exibir no form
            Control[] elementos = { titulo01, titulo02 , btobj01};
            this.Controls.AddRange(elementos);  
            //this.Controls.Add(titulo01);
            //this.Controls.Add(titulo02);
            
        }
        //metodo de evento 
        private void clicar(object sender, EventArgs e)
        {
            MessageBox.Show("Metodo do evento");
        }
    }
}
