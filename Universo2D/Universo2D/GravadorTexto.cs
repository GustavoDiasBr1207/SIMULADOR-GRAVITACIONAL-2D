using System;
using System.IO;
using System.Linq;

namespace Universo
{
    // A classe concreta implementa a lógica para arquivos de texto
    public class GravadorTexto : GravadorUniverso
    {
        public override void GravarUniverso(Universo u, string caminho, int numInterac, int numTempoInterac)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(caminho))
                {
                    // Cabeçalho da simulação
                    sw.WriteLine($"{numInterac};{numTempoInterac}");

                    // Escreve os dados de cada corpo
                    foreach (Corpos corpo in u.getCorpo())
                    {
                        // Formato: nome;massa;posX;posY;posZ;velX;velY;velZ;densidade
                        sw.WriteLine($"{corpo.getNome()};{corpo.getMassa()};{corpo.getPosX()};{corpo.getPosY()};{corpo.getPosZ()};{corpo.getVelX()};{corpo.getVelY()};{corpo.getVelZ()};{corpo.getDensidade()}");
                    }
                }
            }
            catch (Exception ex)
            {
                // Em caso de erro na escrita, notifica o usuário
                System.Windows.Forms.MessageBox.Show($"Erro ao salvar o arquivo: {ex.Message}", "Erro de Salvamento", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        public override void GravarUniversoInicial(Universo u, string caminho)
        {
            // Reutiliza o método principal, passando 0 para as interações
            GravarUniverso(u, caminho, 0, 0);
        }

        public override Universo CarregarUniversoInicial(string caminho)
        {
            int numInterac, numTempoInterac;
            // Reutiliza o método de carregamento de simulação, mas ignora os valores de interações
            return CarregarSimulacao(caminho, out numInterac, out numTempoInterac);
        }

        public override Universo CarregarSimulacao(string caminho, out int numInterac, out int numTempoInterac)
        {
            numInterac = 0;
            numTempoInterac = 0;
            Universo universoCarregado = null;

            try
            {
                using (StreamReader sr = new StreamReader(caminho))
                {
                    universoCarregado = new Universo();
                    string linha;

                    // Lê o cabeçalho
                    if ((linha = sr.ReadLine()) != null)
                    {
                        string[] header = linha.Split(';');
                        if (header.Length >= 2 && int.TryParse(header[0], out numInterac) && int.TryParse(header[1], out numTempoInterac))
                        {
                            // Cabeçalho lido com sucesso
                        }
                    }

                    // Lê os corpos linha por linha
                    while ((linha = sr.ReadLine()) != null)
                    {
                        string[] dados = linha.Split(';');
                        if (dados.Length == 9)
                        {
                            if (double.TryParse(dados[1], out double massa) &&
                                double.TryParse(dados[2], out double posX) &&
                                double.TryParse(dados[3], out double posY) &&
                                double.TryParse(dados[4], out double posZ) &&
                                double.TryParse(dados[5], out double velX) &&
                                double.TryParse(dados[6], out double velY) &&
                                double.TryParse(dados[7], out double velZ) &&
                                double.TryParse(dados[8], out double densidade))
                            {
                                Corpos novoCorpo = new Corpos(dados[0], massa, posX, posY, posZ, velX, velY, velZ, densidade);
                                universoCarregado.setCorpo(novoCorpo, universoCarregado.qtdCorp());
                            }
                        }
                    }
                }
            }
            catch (FileNotFoundException)
            {
                System.Windows.Forms.MessageBox.Show("O arquivo não foi encontrado.", "Erro de Leitura", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return null;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Ocorreu um erro ao carregar o arquivo: {ex.Message}", "Erro de Leitura", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return null;
            }

            return universoCarregado;
        }
    }
}