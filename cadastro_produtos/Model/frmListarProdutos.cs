using CadastroDeProdutos.Backend.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace cadastro_produtos.Model
{
    public partial class frmListarProdutos : Form
    {
        public frmListarProdutos()
        {
            InitializeComponent();
        }

        private void frmListarProdutos_Load(object sender, EventArgs e)
        {
            List<Produto> produtos = Produto.ListarProdutos();

            if (produtos == null  || produtos.Count == 0 )
            {
                MessageBox.Show("Nenhum produto encontrado!",
                    "Informação",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
                return;
            }

            // Preencher o dataGridView com informações do banco
            dgvListarProdutos.DataSource = produtos;


            // alterar nome das colunas 
            if (dgvListarProdutos.Columns.Contains("Id"))
            {
                dgvListarProdutos.Columns["Id"].HeaderText = "Código";
                
            }

            dgvListarProdutos.Columns["id"].HeaderText = "Código";
            dgvListarProdutos.Columns["Nome"].HeaderText = "Produto";
            dgvListarProdutos.Columns["nomeCategoria"].HeaderText = "Categoria";
            dgvListarProdutos.Columns["Preco"].HeaderText = "Preço";
            dgvListarProdutos.Columns["Quantidade"].HeaderText = "Estoque";
            dgvListarProdutos.Columns["Ativo"].HeaderText = "Disponibilidade";


            //Ocultar informações
            dgvListarProdutos.Columns["ImagemURL"].Visible = false;
            dgvListarProdutos.Columns["ImagemBlob"].Visible = false;
            dgvListarProdutos.Columns["ImagemServidor"].Visible = false;
            dgvListarProdutos.Columns["idCategoria"].Visible = false;


            //Definir a ordem das colunas
            dgvListarProdutos.Columns["Id"].DisplayIndex = 0;
            // dgvListarProdutos.Columns["NomeCategoria"].DisplayIndex = 1;


            // Ajustar Largura das colunas
            dgvListarProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvListarProdutos.Columns["id"].Width = 50;
            dgvListarProdutos.Columns["Nome"].Width = 150;
            dgvListarProdutos.Columns["Ativo"].Width = 80;
            dgvListarProdutos.Columns["Quantidade"].Width = 65
                ;
        }
    }
}
