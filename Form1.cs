using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ejercicio2
{
    public partial class Form1 : Form
    {
        private int tiempoTotal;
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtMinutos.Text, out int minutos) &&
                 int.TryParse(txtSegundos.Text, out int segundos))
            {
                tiempoTotal = (minutos * 60) + segundos;

                if (tiempoTotal > 0)
                {
                    timer1.Start();
                    ActualizarLabelTiempo();
                }
                else
                {
                    MessageBox.Show("El tiempo debe ser mayor que cero.");
                }
            }
            else
            {
                MessageBox.Show("Por favor, ingresa valores válidos.");
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (tiempoTotal > 0)
            {
                tiempoTotal--;
                ActualizarLabelTiempo();
            }
            else
            {
                timer1.Stop();
                MessageBox.Show("¡Tiempo agotado!");
            }
        }

        private void ActualizarLabelTiempo()
        {
            int minutosRestantes = tiempoTotal / 60;
            int segundosRestantes = tiempoTotal % 60;
            lblTiempoRestante.Text = $"Tiempo restante: {minutosRestantes:D2}:{segundosRestantes:D2}";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
    
}
