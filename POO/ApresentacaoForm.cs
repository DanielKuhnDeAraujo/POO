using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Linq.Expressions;
namespace POO
{
    internal class ApresentacaoForm: Form
    {
        PictureBox img = new PictureBox();
        Label titulo = new Label();
        Label subtitulo = new Label();
        Button botao1 = new Button();
        Button botao2 = new Button();
        Button botao3= new Button();
        Button botao4= new Button();
        Button botao5= new Button();
        Lesma Gary = new Lesma("Gary", Properties.Resources.gary, (float)1.5);
        Lesma Juliet= new Lesma("Juliet", Properties.Resources.julite, (float)0.5);
        Cobra Salazar = new Cobra("Salazar",Properties.Resources.Salazar, (float)4);
        Cobra Maria = new Cobra("Maria",Properties.Resources.Maria,(float)2);
        Cavalo Jefferson = new Cavalo("Jefferson", Properties.Resources.jeffinho, (float)15);

        Label tituloindi = new Label(); 
        Label tituloespe=   new Label();
        Label txtNome = new Label();
        Label txtIdade = new Label();
        Label txtExpec = new Label();
        Label txtdesc = new Label();
        Label txtSom = new Label();
        Label txtEsp = new Label();


        public ApresentacaoForm()
        {
            this.Text = string.Empty;
            this.Size = new Size(750, 750);
            this.BackColor = Color.Beige;

            titulo.Text = "ANIMAIS";
            titulo.Location = new Point(300,50);
            titulo.Font = new Font("Arial", 24, FontStyle.Bold);
            titulo.ForeColor = Color.Green;
            titulo.AutoSize = true;

            subtitulo.Text = "Conheça os animais do nosso zoológico";
            subtitulo.Location = new Point(230, 100);
            subtitulo.Font = new Font("Arial", 12);
            subtitulo.ForeColor = Color.Green;
            subtitulo.AutoSize = true;

            botao1.Location = new Point(130, 150);
            botao2.Location = new Point(230, 150);
            botao3.Location = new Point(330, 150);
            botao4.Location = new Point(430, 150);
            botao5.Location = new Point(530, 150);

            img.Location = new Point(50,250);
            img.SizeMode = PictureBoxSizeMode.StretchImage;
            img.Height = 350;
            img.Width = 350;

            
            tituloindi.Location = new Point(430, 250);
            tituloindi.Font = new Font("Arial",12, FontStyle.Bold);
            tituloindi.AutoSize = true;
            txtNome.Location = new Point(430, 280);
            txtNome.Font = new Font("Arial", 12);
            txtNome.AutoSize = true;
            txtIdade.Location = new Point(430, 310);
            txtIdade.Font = new Font("Arial", 12);
            txtIdade.AutoSize = true;

            tituloespe.Location = new Point(430, 370);
            tituloespe.Font = new Font("Arial", 12, FontStyle.Bold);
            tituloespe.AutoSize = true;
            txtEsp.Location = new Point(430, 400);
            txtEsp.Font = new Font("Arial", 12);
            txtEsp.AutoSize = true;
            txtExpec.Location = new Point(430, 430);
            txtExpec.Font = new Font("Arial", 12);
            txtExpec.AutoSize = true;
            txtdesc.Location = new Point(430, 490);
            txtdesc.Font = new Font("Arial", 12);
            txtdesc.AutoSize = true;
            txtSom.Location = new Point(430, 460);
            txtSom.Font = new Font("Arial", 12);
            txtSom.AutoSize = true;

            Button[] botoes = { botao1, botao2, botao3,botao4,botao5 };
            foreach (Button i in botoes)
            {
                i.ForeColor = Color.Green;
                i.BackColor = Color.Beige;
            }

            botao1.Text = "Gary";
            botao1.Click += (sender, e) => clicar(sender, e, Gary);
            botao2.Text = "Juliet";
            botao2 .Click += (sender, e) => clicar(sender, e, Juliet);
            botao3.Text = "Salazar";
            botao3.Click += (sender, e) => clicar(sender, e, Salazar);
            botao4.Text = "Maria";
            botao4.Click += (sender, e) => clicar(sender, e, Maria);
            botao5.Text = "Jefferson";
            botao5.Click += (sender, e) => clicar(sender, e, Jefferson);

            Control[] elementos = {tituloespe,txtIdade,txtNome, tituloindi, titulo ,subtitulo,botao1,botao2,botao3,botao4,botao5,img,txtExpec,txtdesc,txtSom,txtEsp};
            this.Controls.AddRange(elementos);  

        }
        private void clicar(object sender, EventArgs e , Animal animal)
        {
            tituloindi.Text = "Informações individuais";
            txtNome.Text ="Nome: " + animal.Nome;
            txtIdade.Text = "Idade: " + animal.Idade + " anos.";

            tituloespe.Text = "Informações da Espécie";
            txtEsp.Text = "Espécie: " + animal.Especie;
            txtExpec.Text = "Expectativa de vida: "+ animal.ExpecVida;
            txtdesc.Text = "Descrição: " + animal.Descricao;
            txtdesc.AutoSize = false;
            txtdesc.Width = 300;
            txtdesc.MaximumSize = new Size(300, 0);
            txtdesc.AutoSize = true;
            txtSom.Text = "Som: " + animal.getSom();


            tituloespe.Text = "Informações da Espécie : ";
            img.Image = animal.Foto;

            
        }



        //MATERIAL DA AULA. COMENTEI PRA NÃO PERDER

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
