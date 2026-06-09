using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mockups_funsis
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnAgendaHorario(object sender, EventArgs e)
        {
            new FormAgendaHorario().ShowDialog();
        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            new FormClientes().ShowDialog();
        }

        private void btnReservas_Click(object sender, EventArgs e)
        {
            new FormReserva().ShowDialog();
        }

        private void btnGestionCanchas_Click(object sender, EventArgs e)
        {
            new FormCanchas().ShowDialog();
        }

        private void btnComprobantes_Click(object sender, EventArgs e)
        {
            new FormPagos().ShowDialog();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            new FormReporte().ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
