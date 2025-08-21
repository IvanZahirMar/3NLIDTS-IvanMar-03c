using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_IvanMar_03c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt1_TextChanged(object sender, EventArgs e)
        {

        }



        private void btnLimpiar_Click(object sender, EventArgs e)
        {
           // if (!string.IsNullOrEmpty(tbCelcius.Text))
           if(tbCelcius.Text!="" ||tbFarenheit.Text!="" || tbKelvin.Text!="")
            {
                //MessageBox.Show("Calculando");
                if((!string.IsNullOrEmpty(tbCelcius.Text)))
                {
                    // float fa = float.Parse(tbFarenheit.Text);
                    // float ce = (fa - 32) * 5.0f / 9.0f;
                    // tbCelcius.Text = ce.ToString();
                    float ce = float.Parse(tbCelcius.Text);
                    float fa2 = (ce * 9f / 5f) + 32;
                    tbFarenheit.Text = fa2.ToString();
                    float ke = ce + 273;
                    tbKelvin.Text = ke.ToString();
                }

                else if((!string.IsNullOrEmpty(tbFarenheit.Text)))
                {
                    float fa = float.Parse(tbFarenheit.Text);
                    float ce = (fa - 32) * 5.0f / 9.0f;
                    tbCelcius.Text = ce.ToString();
                    float ke = ce + 273;
                    tbKelvin.Text = ke.ToString();
                }

                else if ((!string.IsNullOrEmpty(tbKelvin.Text)))
                {

                }
            }
            else
            {
                MessageBox.Show("Ingrese valores para el calculo de temperatura");
            }
        }
        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tbKelvin_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Se borraron los valores ingresados");
            tbCelcius.Text="0";
            tbFarenheit.Text="0";
            tbKelvin.Text="0";
           // tbCelcius.Clear();
            //tbKelvin.Clear();   
            //tbFarenheit.Clear();
        }
    }
}
