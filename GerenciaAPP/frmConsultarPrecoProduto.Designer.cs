namespace GerenciaAPP
{
    partial class frmConsultarPrecoProduto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblDigitarCodigo = new Label();
            lblNomeProduto = new Label();
            lblRetornoPrecoProduto = new Label();
            lblPrecoProduto = new Label();
            lblEstoqueProduto = new Label();
            txtCodigoBarras = new TextBox();
            lblRetornoEstoqueProduto = new Label();
            btnBuscar = new Button();
            SuspendLayout();
            // 
            // lblDigitarCodigo
            // 
            lblDigitarCodigo.AutoSize = true;
            lblDigitarCodigo.Location = new Point(20, 18);
            lblDigitarCodigo.Name = "lblDigitarCodigo";
            lblDigitarCodigo.Size = new Size(165, 15);
            lblDigitarCodigo.TabIndex = 0;
            lblDigitarCodigo.Text = "Informe o código do produto:";
            // 
            // lblNomeProduto
            // 
            lblNomeProduto.AutoSize = true;
            lblNomeProduto.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNomeProduto.Location = new Point(23, 71);
            lblNomeProduto.Name = "lblNomeProduto";
            lblNomeProduto.Size = new Size(0, 30);
            lblNomeProduto.TabIndex = 1;
            // 
            // lblRetornoPrecoProduto
            // 
            lblRetornoPrecoProduto.AutoSize = true;
            lblRetornoPrecoProduto.Location = new Point(130, 110);
            lblRetornoPrecoProduto.Name = "lblRetornoPrecoProduto";
            lblRetornoPrecoProduto.Size = new Size(0, 15);
            lblRetornoPrecoProduto.TabIndex = 2;
            // 
            // lblPrecoProduto
            // 
            lblPrecoProduto.AutoSize = true;
            lblPrecoProduto.Location = new Point(20, 110);
            lblPrecoProduto.Name = "lblPrecoProduto";
            lblPrecoProduto.Size = new Size(103, 15);
            lblPrecoProduto.TabIndex = 3;
            lblPrecoProduto.Text = "Preço do Produto:";
            // 
            // lblEstoqueProduto
            // 
            lblEstoqueProduto.AutoSize = true;
            lblEstoqueProduto.Location = new Point(20, 145);
            lblEstoqueProduto.Name = "lblEstoqueProduto";
            lblEstoqueProduto.Size = new Size(115, 15);
            lblEstoqueProduto.TabIndex = 4;
            lblEstoqueProduto.Text = "Estoque do Produto:";
            // 
            // txtCodigoBarras
            // 
            txtCodigoBarras.Location = new Point(23, 36);
            txtCodigoBarras.Name = "txtCodigoBarras";
            txtCodigoBarras.Size = new Size(289, 23);
            txtCodigoBarras.TabIndex = 5;
            // 
            // lblRetornoEstoqueProduto
            // 
            lblRetornoEstoqueProduto.AutoSize = true;
            lblRetornoEstoqueProduto.Location = new Point(144, 145);
            lblRetornoEstoqueProduto.Name = "lblRetornoEstoqueProduto";
            lblRetornoEstoqueProduto.Size = new Size(0, 15);
            lblRetornoEstoqueProduto.TabIndex = 6;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(318, 36);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 7;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // frmConsultarPrecoProduto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 182);
            Controls.Add(btnBuscar);
            Controls.Add(lblRetornoEstoqueProduto);
            Controls.Add(txtCodigoBarras);
            Controls.Add(lblEstoqueProduto);
            Controls.Add(lblPrecoProduto);
            Controls.Add(lblRetornoPrecoProduto);
            Controls.Add(lblNomeProduto);
            Controls.Add(lblDigitarCodigo);
            Name = "frmConsultarPrecoProduto";
            Text = "GerenciaAPP - Consultar Preço";
            Load += frmConsultarPrecoProduto_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDigitarCodigo;
        private Label lblNomeProduto;
        private Label lblRetornoPrecoProduto;
        private Label lblPrecoProduto;
        private Label lblEstoqueProduto;
        private TextBox txtCodigoBarras;
        private Label lblRetornoEstoqueProduto;
        private Button btnBuscar;
    }
}