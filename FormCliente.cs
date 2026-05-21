using Gerenciamento_de_petshop.entidades;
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
    public partial class FormCliente : Form

    {
        RepositorioCliente repositorio =
new RepositorioCliente();
        public FormCliente()
        {
            InitializeComponent();
        }

            private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNome.Text == "")
                {
                    MessageBox.Show("Digite o nome!");
                    return;
                }

                Cliente cliente = new Cliente();

                cliente.Nome = txtNome.Text;
                cliente.Telefone = txtTelefone.Text;
                cliente.Email = txtEmail.Text;

                repositorio.Inserir(cliente);

                MessageBox.Show("Cliente salvo!");

                listBoxClientes.DataSource = null;

                listBoxClientes.DataSource =
                repositorio.Listar();

                listBoxClientes.DisplayMember = "Nome";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    }

