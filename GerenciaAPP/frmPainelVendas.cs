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
    public partial class frmPainelVendas : Form
    {
        public frmPainelVendas()
        {
            InitializeComponent();
        }

        private void ConfigurarColunasGrid()
        {
            //Criar as colunas
            dgvItensVenda.Columns.Add("colNumero", "ITEM");
            dgvItensVenda.Columns.Add("colDescricao", "PRODUTO");
            dgvItensVenda.Columns.Add("colQtde", "QTDE");
            dgvItensVenda.Columns.Add("colValorUni", "VALOR UNITÁRIO R$");
            dgvItensVenda.Columns.Add("colTotal", "VALOR TOTAL R$");

            dgvItensVenda.Columns["colDescricao"].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            dgvItensVenda.Columns["colValorUni"].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            dgvItensVenda.Columns["colTotal"].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            dgvItensVenda.Columns["colNumero"].Width = 50;

            dgvItensVenda.Columns["colQtde"].Width = 50;
        }

        private void BuscarProduto(string codigo, int qtde)
        {
            Conexao conexao = new Conexao();

            //Validar campo preenchido
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return;
            }

            try
            {

                string sql = "SELECT descricao_produto, " +
                    "preco_venda_produto FROM tblprodutos " +
                    "WHERE (sku_produto = @codigo OR ean_produto = @codigo) AND " +
                    "status_produto = 'A'";

                using (SqlConnection con = conexao.Conectar())
                {
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@codigo", codigo);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            ;
                            if (reader.Read())
                            {
                                string nomeProduto = reader["descricao_produto"].ToString();
                                decimal valorProduto = Convert.ToDecimal(reader["preco_venda_produto"]);

                                lblRetornoProduto.Text = nomeProduto;
                                lblRetornoValor.Text = valorProduto.ToString("C2");

                                AdicionarItemNaTabela(nomeProduto, valorProduto, qtde);

                                txtCodigoBarras.Clear();
                                txtCodigoBarras.Focus();

                            }

                            else
                            {
                                MessageBox.Show("Produto não cadastrado!",
                                    "Aviso!", MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                                txtCodigoBarras.Clear();
                                txtCodigoBarras.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao efetuar a busca: " + ex.Message);
            }
        }

        private void AdicionarItemNaTabela(string nome, decimal valor, int qtde)
        {
            int numItem = dgvItensVenda.Rows.Count + 1;

            //int qtde = 1;

            decimal valorTotalItens = valor * qtde;

            //Adicionar linha no dgv (seguindo a ordem)

            dgvItensVenda.Rows.Add(
                   numItem,
                   nome,
                   qtde,
                   valor.ToString("F2"),
                   valorTotalItens.ToString("F2")
            );

            dgvItensVenda.FirstDisplayedScrollingRowIndex =
                dgvItensVenda.Rows.Count - 1;

            AtualizarTotaisVenda();

        }

        private void ExecutarBusca()
        {
            string entrada = txtCodigoBarras.Text.Trim();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                return;
            }

            string codigoParaBuscar = entrada;

            int qtdePadraoGeral = 1;

            if (entrada.Contains("*"))
            {
                //Dividir o texto

                //Ex.: 7*REF225
                //partes[0] = "7" partes[1] = "REF225"

                string[] partes = entrada.Split('*');

                //A*78559
                if (int.TryParse(partes[0], out int qtdeDigitada))
                {
                    qtdePadraoGeral = qtdeDigitada;

                    codigoParaBuscar = partes[1];
                }

            }
            BuscarProduto(codigoParaBuscar, qtdePadraoGeral);
        }

        private void AtualizarTotaisVenda()
        {
            decimal subTotalGeral = 0;

            //Passar de linha em linha no grid

            foreach (DataGridViewRow linha in dgvItensVenda.Rows)
            {
                if (linha.Cells["colTotal"].Value != null)
                {
                    subTotalGeral += Convert.ToDecimal(linha.Cells["colTotal"].Value);

                }
            }
            lblRetornoSubTotal.Text = subTotalGeral.ToString("C2");
        }

        private void ReorganizarNumeracaoItens()
        {
            int contador = 1;

            foreach (DataGridViewRow linha in dgvItensVenda.Rows)
            {
                linha.Cells["colNumero"].Value = contador;
                contador++;
            }
        }



        private void txtCodigoBarras_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscarProduto_Click(object sender, EventArgs e)
        {
            ExecutarBusca();
        }

        private void frmPainelVendas_Load(object sender, EventArgs e)
        {
            ConfigurarColunasGrid();
        }

        private void txtCodigoBarras_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; //Tirar Som
                ExecutarBusca();
            }
        }

        private void btnRemoverItem_Click(object sender, EventArgs e)
        {
            //Contando se existem itens.
            if (dgvItensVenda.Rows.Count == 0)
            {
                MessageBox.Show("Não há itens " +
                    "para executar a remoção!", "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            if (dgvItensVenda.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show("Deseja" +
                    " realmente remover este item da venda?",
                    "Alerta de Remoção",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    //Pegar o índice da linha
                    int linhaIndex = dgvItensVenda.CurrentRow.Index;

                    //Remover item
                    dgvItensVenda.Rows.RemoveAt(linhaIndex);

                    //Atualização dos índices de itens
                    ReorganizarNumeracaoItens();
                    //Atualização dos valores
                    AtualizarTotaisVenda();

                }
            }

        }




        private void frmPainelVendas_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F7)
            {
                e.SuppressKeyPress = true;
                btnRemoverItem_Click(sender, e);
            }

            if (e.KeyCode == Keys.F8)
            {
                e.SuppressKeyPress = true;
                btnLimparVenda_Click(sender, e);
            }

            if (e.KeyCode == Keys.F3)
            {
                e.SuppressKeyPress = true;
                btnConsultarPreco_Click(sender, e);
            }
        }

        private void btnLimparVenda_Click(object sender, EventArgs e)
        {
            if (dgvItensVenda.Rows.Count == 0
                && string.IsNullOrWhiteSpace(txtCodigoBarras.Text))
            {
                return;
            }

            if (dgvItensVenda.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show("Deseja" +
                    " realmente remover os itens de venda?",
                    "Alerta de Remoção",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {

                    //Remover item
                    dgvItensVenda.Rows.Clear();

                    //Atualização dos valores
                    AtualizarTotaisVenda();
                }
            }
        }

        private void btnConsultarPreco_Click(object sender, EventArgs e)
        {
            frmConsultarPrecoProduto frmConsPreco = 
                new frmConsultarPrecoProduto();
            frmConsPreco.ShowDialog();
        }
    }
}
