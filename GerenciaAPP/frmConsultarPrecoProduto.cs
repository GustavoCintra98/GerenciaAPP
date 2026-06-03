using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GerenciaAPP
{
    public partial class frmConsultarPrecoProduto : Form
    {
        public frmConsultarPrecoProduto()
        {
            InitializeComponent();
        }

        private void ConsultarPrecoProduto(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return;
            }

            try
            {
                Conexao conexao = new Conexao();

                string sql = "SELECT descricao_produto," +
                    "preco_venda_produto FROM tblprodutos " +
                    "WHERE (sku_produto = @codigo OR " +
                    "ean_produto = @codigo) AND status_produto = 'A'";

                using (SqlConnection con = conexao.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@codigo", codigo);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblNomeProduto.Text =
                                    reader["descricao_produto"].ToString();

                                decimal preco = Convert.ToDecimal(
                                    reader["preco_venda_produto"]);

                                lblRetornoPrecoProduto.Text = preco.ToString("C2");
                            }

                            else
                            {
                                MessageBox.Show("Produto não cadastrado!", "Aviso!",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }

            }

            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar produto: " + ex.Message);
            }

        }

        private void frmConsultarPrecoProduto_Load(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            ConsultarPrecoProduto(txtCodigoBarras.Text);
        }
    }
}
