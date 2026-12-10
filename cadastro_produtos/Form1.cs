using cadastro_produtos.Model;
using CadastroDeProdutos.Backend.Model;
using System.Windows.Forms.Design;

namespace cadastro_produtos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            picImagemProduto.Click += btnSelecionarArquivo_Click;

        }

        private void btnSelecionarArquivo_Click(object? sender, EventArgs e)
        {
            // Configuração da caixa de dialogo (OpenFileDialog)
            // Caixa de dialogo para trabalhar com arquivos
            fDialogImgProduto.InitialDirectory = "C:\\";
            fDialogImgProduto.Title = "Seleciome a imagem";
            fDialogImgProduto.FileName = "";
            fDialogImgProduto.Filter = "Arquivos de Imagem (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            fDialogImgProduto.ShowDialog();

            if (fDialogImgProduto.FileName != "")
            {
                // Obtem o caminho da imagem
                string caminhoArquivo = fDialogImgProduto.FileName;

                //Adiciona a imagem o no picturebox
                picImagemProduto.Image = System.Drawing.Image.FromFile(caminhoArquivo);
            }


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbCategoriaProduto.DataSource = Categoria.ListarCategorias();
            cmbCategoriaProduto.DisplayMember = "Nome";
            cmbCategoriaProduto.ValueMember = "Id";
            cmbCategoriaProduto.SelectedIndex = -1;
            rbAtivado.Checked = true;

        }

        private void cmbCategoriaProduto_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {

            string nomeProduto = txtNomeProduto.Text;
            int categoriaId = Convert.ToInt32(cmbCategoriaProduto.SelectedValue);
            decimal preco = Convert.ToDecimal(txtPreco.Text);
            int quantidade = Convert.ToInt32((txtQuantidade.Text));

            //Recuperando o radioButton selecionado método HARD
            bool situacao = rbAtivado.Checked;

            //Recuperando bytes da imagem
            byte[] imagemBlob = File.ReadAllBytes(fDialogImgProduto.FileName);

            //Recuperando URL da imagem
            string strImagem = fDialogImgProduto.FileName;

            MessageBox.Show(strImagem);


            Produto novoProduto = new Produto(nomeProduto, categoriaId, preco,
                quantidade, situacao, strImagem, imagemBlob, "");

            if (Produto.CadastrarProduto(novoProduto) > 0)
            {
                MessageBox.Show("Produto cadastrado com sucesso!");
            }

        }

        private void listaDeProdutosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmListarProdutos frmlistarProdutos = new frmListarProdutos();

            frmlistarProdutos.ShowDialog();
        }
    }
}

