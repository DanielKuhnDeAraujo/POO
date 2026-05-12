using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Net.Http.Headers;
namespace POO
{
    internal class ApresentacaoForm: Form
    {
        public ApresentacaoForm()
        {
            this.Text = string.Empty;
            this.Size = new Size(500, 500);
            Control[] elementos = {};
            this.Controls.AddRange(elementos);

            Lesma Gary = new Lesma("Gary",Properties.Resources.gary,(float)1.5);
        }



        //MATERIAL DA AULA. COMENTEI PRA NÃO PERDE

        //PictureBox img =new PictureBox();
        //Label titulo02 = new Label();
        //Label txtAno = new Label();
        //Label txtModelo = new Label();
        //Label txtVelocidade = new Label();
        //Automovel obj01 =new Automovel();
        ////Objeto 
        //Button btobj01 = new Button();
        //// CONSTRUTOR
        //public ApresentacaoForm ()
        //{
        //    this.Text = string.Empty;
        //    this.Size = new Size(500,500);

        //    //BOTÃO
        //    btobj01.Text = " Clicar ";
        //    btobj01.Location = new Point(100, 50);
        //    btobj01.Click += clicar;
        //    //CARRO
        //    //adcionar a MARCA
        //    obj01.Marca =("Ford");
        //    obj01.Ano = 2025;
        //    obj01.Modelo = "SL.a";
        //    obj01.Velocidade = "300km/h (mínimo)";

        //    titulo02.Text = "Marca : " + obj01.Marca;
        //    txtAno.Text = "Ano :" + obj01.Ano;
        //    txtModelo.Text = "Modelo :" + obj01.Modelo;
        //    txtVelocidade.Text = "Velocidade :" + obj01.Velocidade;

        //    titulo02.Location = new Point(100, 100);
        //    txtAno.Location = new Point(100, 150);
        //    txtModelo.Location = new Point(100, 200);
        //    txtVelocidade.Location = new Point(100, 250);



        //    //COLOCAR IMAGEM
        //    img.Image = Image.FromFile(@"C:\Users\LabInfo\Downloads\xibilirim\POO\POO\img\frod.png");
        //    img.SizeMode = PictureBoxSizeMode.AutoSize;
        //    img.Width = 200;
        //    img.Height = 200;
        //    this.img.Location = new Point(200, 200);

        //    //fazer o elemento exibir no form
        //    Control[] elementos = { img, titulo02, txtAno, txtModelo, txtVelocidade, btobj01, };
        //    this.Controls.AddRange(elementos);
        //    //this.Controls.Add(titulo01);
        //    //this.Controls.Add(titulo02);
        //}
        ////metodo de evento 
        //private void clicar(object sender, EventArgs e)
        //{
        //    MessageBox.Show("Metodo do evento");
        //}
    }
    }
