namespace cadastro_produtos
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtNomeProduto = new TextBox();
            label2 = new Label();
            picImagemProduto = new PictureBox();
            label3 = new Label();
            label4 = new Label();
            cmbCategoriaProduto = new ComboBox();
            txtPreco = new TextBox();
            txtQuantidade = new TextBox();
            label5 = new Label();
            btnSelecionar = new Button();
            btnSalvar = new Button();
            grpSelecionar = new GroupBox();
            rbDesativado = new RadioButton();
            rbAtivado = new RadioButton();
            fDialogImgProduto = new OpenFileDialog();
            menuStrip1 = new MenuStrip();
            listaDeProdutosToolStripMenuItem = new ToolStripMenuItem();
            listaDeProdutosToolStripMenuItem1 = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)picImagemProduto).BeginInit();
            grpSelecionar.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 24);
            label1.Name = "label1";
            label1.Size = new Size(139, 20);
            label1.TabIndex = 0;
            label1.Text = "Nome do produto:";
            // 
            // txtNomeProduto
            // 
            txtNomeProduto.Location = new Point(12, 53);
            txtNomeProduto.Name = "txtNomeProduto";
            txtNomeProduto.Size = new Size(336, 23);
            txtNomeProduto.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(372, 9);
            label2.Name = "label2";
            label2.Size = new Size(71, 20);
            label2.TabIndex = 2;
            label2.Text = "Imagem:";
            // 
            // picImagemProduto
            // 
            picImagemProduto.BackColor = SystemColors.ControlLight;
            picImagemProduto.Location = new Point(372, 37);
            picImagemProduto.Name = "picImagemProduto";
            picImagemProduto.Size = new Size(212, 209);
            picImagemProduto.SizeMode = PictureBoxSizeMode.Zoom;
            picImagemProduto.TabIndex = 3;
            picImagemProduto.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 229);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 4;
            label3.Text = "Preço";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 82);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 5;
            label4.Text = "Categoria";
            // 
            // cmbCategoriaProduto
            // 
            cmbCategoriaProduto.BackColor = SystemColors.Control;
            cmbCategoriaProduto.FormattingEnabled = true;
            cmbCategoriaProduto.Location = new Point(12, 105);
            cmbCategoriaProduto.Name = "cmbCategoriaProduto";
            cmbCategoriaProduto.Size = new Size(121, 23);
            cmbCategoriaProduto.TabIndex = 6;
            cmbCategoriaProduto.SelectedIndexChanged += cmbCategoriaProduto_SelectedIndexChanged;
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(12, 252);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(139, 23);
            txtPreco.TabIndex = 7;
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(166, 252);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(139, 23);
            txtQuantidade.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(166, 229);
            label5.Name = "label5";
            label5.Size = new Size(94, 20);
            label5.TabIndex = 8;
            label5.Text = "Quantidade:";
            // 
            // btnSelecionar
            // 
            btnSelecionar.Location = new Point(372, 252);
            btnSelecionar.Name = "btnSelecionar";
            btnSelecionar.Size = new Size(212, 23);
            btnSelecionar.TabIndex = 10;
            btnSelecionar.Text = "Selecionar";
            btnSelecionar.UseVisualStyleBackColor = true;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = SystemColors.HotTrack;
            btnSalvar.ForeColor = SystemColors.ButtonHighlight;
            btnSalvar.Location = new Point(23, 369);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(205, 69);
            btnSalvar.TabIndex = 11;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // grpSelecionar
            // 
            grpSelecionar.Controls.Add(rbDesativado);
            grpSelecionar.Controls.Add(rbAtivado);
            grpSelecionar.Location = new Point(148, 82);
            grpSelecionar.Name = "grpSelecionar";
            grpSelecionar.Size = new Size(200, 80);
            grpSelecionar.TabIndex = 12;
            grpSelecionar.TabStop = false;
            grpSelecionar.Text = "Selecionar";
            // 
            // rbDesativado
            // 
            rbDesativado.AutoSize = true;
            rbDesativado.Location = new Point(100, 48);
            rbDesativado.Name = "rbDesativado";
            rbDesativado.Size = new Size(73, 19);
            rbDesativado.TabIndex = 1;
            rbDesativado.TabStop = true;
            rbDesativado.Text = "Desativar";
            rbDesativado.UseVisualStyleBackColor = true;
            // 
            // rbAtivado
            // 
            rbAtivado.AutoSize = true;
            rbAtivado.Location = new Point(6, 48);
            rbAtivado.Name = "rbAtivado";
            rbAtivado.Size = new Size(56, 19);
            rbAtivado.TabIndex = 0;
            rbAtivado.TabStop = true;
            rbAtivado.Text = "Ativar";
            rbAtivado.UseVisualStyleBackColor = true;
            // 
            // fDialogImgProduto
            // 
            fDialogImgProduto.FileName = "openFileDialog1";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { listaDeProdutosToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(645, 24);
            menuStrip1.TabIndex = 13;
            menuStrip1.Text = "menuStrip1";
            // 
            // listaDeProdutosToolStripMenuItem
            // 
            listaDeProdutosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { listaDeProdutosToolStripMenuItem1 });
            listaDeProdutosToolStripMenuItem.Name = "listaDeProdutosToolStripMenuItem";
            listaDeProdutosToolStripMenuItem.Size = new Size(50, 20);
            listaDeProdutosToolStripMenuItem.Text = "Menu";
            // 
            // listaDeProdutosToolStripMenuItem1
            // 
            listaDeProdutosToolStripMenuItem1.Name = "listaDeProdutosToolStripMenuItem1";
            listaDeProdutosToolStripMenuItem1.Size = new Size(180, 22);
            listaDeProdutosToolStripMenuItem1.Text = "Lista de produtos";
            listaDeProdutosToolStripMenuItem1.Click += listaDeProdutosToolStripMenuItem1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(645, 450);
            Controls.Add(grpSelecionar);
            Controls.Add(btnSalvar);
            Controls.Add(btnSelecionar);
            Controls.Add(txtQuantidade);
            Controls.Add(label5);
            Controls.Add(txtPreco);
            Controls.Add(cmbCategoriaProduto);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(picImagemProduto);
            Controls.Add(label2);
            Controls.Add(txtNomeProduto);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picImagemProduto).EndInit();
            grpSelecionar.ResumeLayout(false);
            grpSelecionar.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNomeProduto;
        private Label label2;
        private PictureBox picImagemProduto;
        private Label label3;
        private Label label4;
        private ComboBox cmbCategoriaProduto;
        private TextBox txtPreco;
        private TextBox txtQuantidade;
        private Label label5;
        private Button btnSelecionar;
        private Button btnSalvar;
        private GroupBox grpSelecionar;
        private RadioButton rbDesativado;
        private RadioButton rbAtivado;
        private OpenFileDialog fDialogImgProduto;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem listaDeProdutosToolStripMenuItem;
        private ToolStripMenuItem listaDeProdutosToolStripMenuItem1;
    }
}
