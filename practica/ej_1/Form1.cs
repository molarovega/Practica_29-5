using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ej_1.Models;

namespace ej_1
{
    public partial class Form1 : Form
    {

        ExpedienteService servicio = new ExpedienteService();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            
        }
    }
}
