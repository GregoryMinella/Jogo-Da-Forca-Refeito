using System;
using System.Drawing;
using System.Windows.Forms;

namespace Jogo_da_Forca_O_FIM
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        string escondido = "";
        int erros = 0;

        void ButtonOKClick(object sender, EventArgs e)
        {
        	string palavra = textBox1.Text;
            escondido = "";

            for (int i = 0; i < palavra.Length; i++)
            {
                escondido += "?";
            }

            label2.Text = escondido;
            label3.Text = "Adivinhe a Palavra:";

            label1.Visible = false;
            buttonOK.Visible = false;
            textBox1.Visible = false;
        }
		void Button1Click(object sender, EventArgs e)
		{
			Button btn = sender as Button;
			
			string palavra = textBox1.Text;
			string novoEscondido = "";
			bool acertou = false;
			
			for (int i = 0; i < palavra.Length; i++)
			{
				if (palavra[i].ToString() == btn.Text)
				{
					novoEscondido += btn.Text;
					acertou = true;
					btn.BackColor = Color.Green;
					btn.Enabled = false;
				}
				else
				{
					novoEscondido += escondido[i];
				}
			}
			
			if (!acertou)
			{
				erros++;
				pictureBox1.Load("erros" + erros + ".png");
				btn.BackColor = Color.Red;
				btn.Enabled = false;
				
			}
			
			escondido = novoEscondido;
			label2.Text = escondido;
			label4.Text = "erros: " + erros;
			
			if (escondido == palavra)
			{
				MessageBox.Show("Parabens! você ganhou !!!");
				label3.Text = "Parabens! você ganhou !!!";
				panel1.Enabled = false;
			}

			if (erros >= 7)
			{
				MessageBox.Show("Você perdeu! a palavra era: " + palavra);
				label3.Text = "Você perdeu! a palavra era: " + palavra;
				panel1.Enabled = false;
			}			
		}
		void Button26Click(object sender, EventArgs e)
		{
			//Application.Restart();
			
			 // Reseta variáveis
		   	erros = 0;
		    escondido = "";
		    label2.Text = "";
		    label3.Text = "";
		    label4.Text = "erros: 0";
		    pictureBox1.Load("inicio.png");
		
		    label1.Visible = true;
		    buttonOK.Visible = true;
		    textBox1.Visible = true;
		    textBox1.Text = "";
		
		    // reativa todos os botões do painel
		    foreach (Button b in panel1.Controls)
		    {
		        b.Enabled = true;
		        b.BackColor = SystemColors.Control;
		    }
		
		    panel1.Enabled = true;
		}
    }
}