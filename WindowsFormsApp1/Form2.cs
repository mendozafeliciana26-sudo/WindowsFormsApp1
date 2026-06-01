using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)




        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            byte nota1 = byte.Parse(TextNota1.Text); // aqui estamos guardando una variable utilizando nuetr    

            byte nota2 = byte.Parse(TextNota2.Text); // aqui estamos guardando una variable utilizando nuetr    
            byte nota3 = byte.Parse(TextNota3.Text); // aqui estamos guardando una variable utilizando nuetr    
            byte nota4 = byte.Parse(TextNota4.Text); // aqui estamos guardando una variable utilizando nuetr    

            float promedio = ((nota1 + nota2+ nota3 +nota4) / 4);//esta es laformula de nuestro promedio 
            MessageBox.Show("El resultado es" + promedio);// Muetra el mensaje en pantalla

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}
