namespace GerenciaAPP
{
    partial class frmAplicarDesconto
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
            lblValor = new Label();
            txtValor = new TextBox();
            rdbPercentual = new RadioButton();
            rdbReal = new RadioButton();
            btnAplicar = new Button();
            SuspendLayout();
            // 
            // lblValor
            // 
            lblValor.AutoSize = true;
            lblValor.Location = new Point(12, 18);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(36, 15);
            lblValor.TabIndex = 0;
            lblValor.Text = "Valor:";
            // 
            // txtValor
            // 
            txtValor.Location = new Point(12, 36);
            txtValor.Name = "txtValor";
            txtValor.Size = new Size(194, 23);
            txtValor.TabIndex = 1;
            // 
            // rdbPercentual
            // 
            rdbPercentual.AutoSize = true;
            rdbPercentual.Location = new Point(12, 65);
            rdbPercentual.Name = "rdbPercentual";
            rdbPercentual.Size = new Size(102, 19);
            rdbPercentual.TabIndex = 2;
            rdbPercentual.TabStop = true;
            rdbPercentual.Text = "% - Percentual";
            rdbPercentual.UseVisualStyleBackColor = true;
            // 
            // rdbReal
            // 
            rdbReal.AutoSize = true;
            rdbReal.Location = new Point(112, 65);
            rdbReal.Name = "rdbReal";
            rdbReal.Size = new Size(71, 19);
            rdbReal.TabIndex = 3;
            rdbReal.TabStop = true;
            rdbReal.Text = "R$ - Real";
            rdbReal.UseVisualStyleBackColor = true;
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(12, 125);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(194, 36);
            btnAplicar.TabIndex = 4;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;
            // 
            // frmAplicarDesconto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(221, 200);
            Controls.Add(btnAplicar);
            Controls.Add(rdbReal);
            Controls.Add(rdbPercentual);
            Controls.Add(txtValor);
            Controls.Add(lblValor);
            Name = "frmAplicarDesconto";
            Text = "GerenciaAPP - Aplicar Desconto";
            Load += frmAplicarDesconto_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblValor;
        private TextBox txtValor;
        private RadioButton rdbPercentual;
        private RadioButton rdbReal;
        private Button btnAplicar;
    }
}