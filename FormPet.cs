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
    public partial class FormPet : Form
    {
        RepositorioPet repositorio =
new RepositorioPet();
        public FormPet()
        {
            InitializeComponent();
        }

        private void FormPet_Load(object sender, EventArgs e)
        {
            comboBoxTipo.Items.Add("Cachorro");
            comboBoxTipo.Items.Add("Gato");
            comboBoxTipo.Items.Add("Ave");

            comboBoxServico.Items.Add("Banho");
            comboBoxServico.Items.Add("Tosa");
            comboBoxServico.Items.Add("Vacina");
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNome.Text == "")
                {
                    MessageBox.Show("Digite o nome do pet!");
                    return;
                }

                if (comboBoxTipo.Text == "")
                {
                    MessageBox.Show("Escolha o tipo!");
                    return;
                }

                Pet pet = new Pet();

                pet.Nome = txtNome.Text;
                pet.Tipo = comboBoxTipo.Text;
                pet.Raca = txtRaca.Text;

                repositorio.Inserir(pet);

                MessageBox.Show("Pet salvo!");

                listBoxPets.DataSource = null;

                listBoxPets.DataSource =
                repositorio.Listar();

                listBoxPets.DisplayMember = "Nome";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    }

