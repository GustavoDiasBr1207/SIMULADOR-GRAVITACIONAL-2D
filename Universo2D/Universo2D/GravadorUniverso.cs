using System;
using System.IO;
using System.Linq;

namespace Universo
{
    // A classe abstrata define o contrato para gravação e carregamento
    public abstract class GravadorUniverso
    {
        public abstract void GravarUniversoInicial(Universo universo, string caminho);
        public abstract void GravarUniverso(Universo universo, string caminho, int numInterac, int numTempoInterac);
        public abstract Universo CarregarUniversoInicial(string caminho);
        public abstract Universo CarregarSimulacao(string caminho, out int numInterac, out int numTempoInterac);
    }

    // A classe concreta implementa a lógica para arquivos de texto
    public class GravadorTexto : GravadorUniverso
    {
        public override void GravarUniversoInicial(Universo universo, string caminho)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(caminho))
                {
                    sw.WriteLine(universo.qtdCorp());
                    for (int i = 0; i < universo.qtdCorp(); i++)
                    {
                        Corpos cp = universo.getCorpo(i);
                        if (cp != null && cp.getVal())
                        {
                            string linha = $"{cp.getNome()};{cp.getMassa()};{cp.getRaio()};{cp.getPosX()};{cp.getPosY()};{cp.getVelX()};{cp.getVelY()}";
                            sw.WriteLine(linha);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao gravar o arquivo inicial: " + ex.Message);
            }
        }

        public override void GravarUniverso(Universo universo, string caminho, int numInterac, int numTempoInterac)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(caminho))
                {
                    sw.WriteLine($"{universo.qtdCorp()};{numInterac};{numTempoInterac}");
                    for (int i = 0; i < universo.qtdCorp(); i++)
                    {
                        Corpos cp = universo.getCorpo(i);
                        if (cp != null && cp.getVal())
                        {
                            string linha = $"{cp.getNome()};{cp.getMassa()};{cp.getRaio()};{cp.getPosX()};{cp.getPosY()};{cp.getVelX()};{cp.getVelY()}";
                            sw.WriteLine(linha);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao gravar a simulação: " + ex.Message);
            }
        }

        public override Universo CarregarUniversoInicial(string caminho)
        {
            Universo universo = new Universo();
            try
            {
                using (StreamReader sr = new StreamReader(caminho))
                {
                    int numCorpos = int.Parse(sr.ReadLine());
                    for (int i = 0; i < numCorpos; i++)
                    {
                        string[] valores = sr.ReadLine().Split(';');
                        Corpos cp = new Corpos(
                            valores[0],
                            double.Parse(valores[1]),
                            double.Parse(valores[3]),
                            double.Parse(valores[4]),
                            0,
                            double.Parse(valores[5]),
                            double.Parse(valores[6]),
                            0,
                            double.Parse(valores[1]) / Math.Pow(double.Parse(valores[2]), 3) * (3 / (4 * Math.PI))
                        );
                        universo.setCorpo(cp, i);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao carregar o arquivo inicial: " + ex.Message);
                return null; // Retorna null em caso de erro
            }
            return universo;
        }

        public override Universo CarregarSimulacao(string caminho, out int numInterac, out int numTempoInterac)
        {
            Universo universo = new Universo();
            numInterac = 0;
            numTempoInterac = 0;

            try
            {
                using (StreamReader sr = new StreamReader(caminho))
                {
                    string[] cabecalho = sr.ReadLine().Split(';');
                    int numCorpos = int.Parse(cabecalho[0]);
                    numInterac = int.Parse(cabecalho[1]);
                    numTempoInterac = int.Parse(cabecalho[2]);

                    for (int i = 0; i < numCorpos; i++)
                    {
                        string[] valores = sr.ReadLine().Split(';');
                        Corpos cp = new Corpos(
                            valores[0],
                            double.Parse(valores[1]),
                            double.Parse(valores[3]),
                            double.Parse(valores[4]),
                            0,
                            double.Parse(valores[5]),
                            double.Parse(valores[6]),
                            0,
                            double.Parse(valores[1]) / Math.Pow(double.Parse(valores[2]), 3) * (3 / (4 * Math.PI))
                        );
                        universo.setCorpo(cp, i);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao carregar a simulação: " + ex.Message);
                return null; // Retorna null em caso de erro
            }
            return universo;
        }
    }
}