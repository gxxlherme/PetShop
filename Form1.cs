using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gerenciamento_de_petshop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            FormCliente tela = new FormCliente();
            tela.Show();
        }

        private void btnPets_Click(object sender, EventArgs e)
        {
         
            FormPet tela = new FormPet();
            tela.Show();
        }
    }
    }

