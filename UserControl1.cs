using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void UserControl1_Load(object sender, EventArgs e)
        {

        }

        private void labeld_Click(object sender, EventArgs e)
        {

        }
        private void buttona_Click(object sender, EventArgs e)
        {
            
            if (tbCelsius.Text != "" || tbFahrenheit.Text != "" || tbKelvin.Text != "")
            {
                
                if (!string.IsNullOrEmpty(tbCelsius.Text))
                {
                    float Ce = float.Parse(tbCelsius.Text);
                    float Fa2 = (Ce * 9f / 5f) + 32;
                    tbFahrenheit.Text = Fa2.ToString();
                    float Ke = Ce + 273;
                    tbKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(tbFahrenheit.Text))
                {
                    float Fa = float.Parse(tbFahrenheit.Text);
                    float Ce = (Fa - 32) * 5.0f / 9.0f;
                    tbCelsius.Text = Ce.ToString();
                    float Ke = Ce + 273;
                    tbKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(tbCelsius.Text))
                {
                    float Ke = float.Parse(tbCelsius.Text);
                    float Ce = Ke - 273;
                    tbCelsius.Text = Ce.ToString();
                    float Fa2 = (Ce * 9f / 5f) + 32;
                    tbFahrenheit.Text = Fa2.ToString();
                }
            }
            else
            {
                MessageBox.Show("Ingrese valores para el calculo de temperatura");
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Se Borraron los valores del los TextBox");
        
            tbCelsius.Clear();
            tbFahrenheit.Clear();
            tbCelsius.Clear();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}

