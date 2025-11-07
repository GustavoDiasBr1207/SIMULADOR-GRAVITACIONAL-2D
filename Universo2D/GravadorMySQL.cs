using System;
using System.Windows.Forms;

namespace Universo
{
    public class GravadorMySQL : GravadorUniverso
    {
        private string connectionString = "Server=localhost;Database=universo_db;Uid=root;Pwd=Byfc550124150;";

        public override void GravarUniversoInicial(Universo universo, string nomeSimulacao)
        {
            SalvarSimulacao(universo, nomeSimulacao, 0, 0);
        }

        public override void GravarUniverso(Universo universo, string nomeSimulacao, int numInterac, int numTempoInterac)
        {
            SalvarSimulacao(universo, nomeSimulacao, numInterac, numTempoInterac);
        }

        public override Universo CarregarUniverso(string idSimulacaoStr, out int numInterac, out int numTempoInterac)
        {
            numInterac = 0;
            numTempoInterac = 0;
            if (int.TryParse(idSimulacaoStr, out int idSimulacao))
            {
                return CarregarSimulacao(idSimulacao, out numInterac, out numTempoInterac);
            }
            MessageBox.Show("ID de simulação inválido.", "Erro de Carregamento", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return null;
        }

        public int SalvarSimulacao(Universo u, string nomeSimulacao, int numInterac, int numTempoInterac)
        {
            // Esta funcionalidade está temporariamente desativada.
            MessageBox.Show("A gravação em MySQL está temporariamente desativada.", "Funcionalidade Desativada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return 0;
        }

        public Universo CarregarSimulacao(int idSimulacao, out int numInterac, out int numTempoInterac)
        {
            // Esta funcionalidade está temporariamente desativada.
            numInterac = 0;
            numTempoInterac = 0;
            MessageBox.Show("O carregamento do MySQL está temporariamente desativado.", "Funcionalidade Desativada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        public bool TestarConexao()
        {
            // Esta funcionalidade está temporariamente desativada.
            MessageBox.Show("O teste de conexão com o MySQL está temporariamente desativado.", "Funcionalidade Desativada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }
    }
}