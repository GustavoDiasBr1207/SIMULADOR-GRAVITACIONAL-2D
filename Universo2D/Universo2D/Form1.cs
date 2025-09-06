using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;


namespace Universo
{
    public partial class Form1 : Form
    {
        private Graphics g;
        private Universo U, Uinicial;
        private int numCorpos, numInterac, numTempoInterac;

        public Form1()
        {
            InitializeComponent();
            U = new Universo();
            Uinicial = new Universo();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Use int.TryParse para uma conversão segura e evitar erros
            if (int.TryParse(qtdCorpos.Text, out numCorpos) &&
                int.TryParse(valXMax.Text, out int xMax) &&
                int.TryParse(valYMax.Text, out int yMax) &&
                int.TryParse(masMin.Text, out int mMin) &&
                int.TryParse(masMax.Text, out int mMax))
            {
                progressBar1.Value = 0;

                // Cria corpos aleatórios com base nos limites fornecidos
                U.carCorp(numCorpos, 0, xMax, 0, yMax, mMin, mMax);

                Uinicial = new Universo();
                Uinicial.copiaUniverso(U);
                qtdCorposAtual.Text = U.qtdCorp().ToString();
                Form1.ActiveForm?.Refresh();
            }
            else
            {
                MessageBox.Show("Por favor, insira valores numéricos válidos.", "Erro de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Converte valores de entrada de forma segura
            if (!int.TryParse(qtdInterac.Text, out numInterac) || !int.TryParse(qtdTempoInterac.Text, out numTempoInterac))
            {
                MessageBox.Show("Insira valores numéricos válidos para interações e tempo.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            progressBar1.Maximum = numInterac;
            progressBar1.Minimum = 0;

            if (radioButton1.Checked)
            {
                // Executa simulação com atualização visual a cada 100 iterações
                for (int i = 0; i <= numInterac; i++)
                {
                    U.interCorp(numTempoInterac);
                    progressBar1.Value = i;
                    if (i % 100 == 0 && Form1.ActiveForm != null)
                    {
                        Form1.ActiveForm.Refresh();
                    }
                }
            }
            else if (radioButton2.Checked)
            {
                // Executa simulação sem atualização visual até o final
                for (int i = 0; i <= numInterac; i++)
                {
                    U.interCorp(numTempoInterac);
                    progressBar1.Value = i;
                }
                Form1.ActiveForm?.Refresh();
            }
            else if (radioButton3.Checked)
            {
                using (SaveFileDialog saveFileDialog1 = new SaveFileDialog())
                {
                    saveFileDialog1.Filter = "Arquivos Universo|*.uni|Todos os arquivos|*.*";
                    saveFileDialog1.Title = "Salvar arquivo de simulação";
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        GravadorUniverso gravador = new GravadorTexto();
                        // Grava o estado final do universo após todas as iterações
                        gravador.GravarUniverso(U, saveFileDialog1.FileName, numInterac, numTempoInterac);
                    }
                }
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs pe)
        {
            Corpos cp;
            float prop = 1, propX = 1, propY = 1;
            float deslocX = 0, deslocY = 0, maxX = 0, maxY = 0;
            double posX = 0, posY = 0;
            int qtdCp;

            if (Form1.ActiveForm != null)
            {
                if (string.IsNullOrEmpty(valXMax.Text))
                {
                    valXMax.Text = (Form1.ActiveForm.Size.Width - 50).ToString();
                    valYMax.Text = (Form1.ActiveForm.Size.Height - 50).ToString();
                }

                float W = Form1.ActiveForm.Size.Width - 50;
                float H = Form1.ActiveForm.Size.Height - 50;
                if (U != null)
                {
                    g = pe.Graphics;
                    qtdCp = U.qtdCorp();

                    // Calcula os limites mínimo e máximo para normalizar a visualização
                    for (int i = 0; i < qtdCp; i++)
                    {
                        cp = U.getCorpo(i);
                        if (cp != null && cp.getVal())
                        {
                            posX = cp.getPosX();
                            posY = cp.getPosY();
                            deslocX = Math.Min(deslocX, (float)posX);
                            deslocY = Math.Min(deslocY, (float)posY);
                            maxX = Math.Max(maxX, (float)posX);
                            maxY = Math.Max(maxY, (float)posY);
                        }
                    }

                    propX = (maxX - deslocX) > W ? (maxX - deslocX) / W : 1;
                    propY = (maxY - deslocY) > H ? (maxY - deslocY) / H : 1;
                    prop = Math.Max(propX, propY);

                    txtProporcao.Text = (1 / prop).ToString();
                    qtdCorposAtual.Text = qtdCp.ToString();

                    // Desenha cada corpo visível na tela
                    for (int i = 0; i < qtdCp; i++)
                    {
                        cp = U.getCorpo(i);
                        if (cp != null && cp.getVal())
                        {
                            posX = cp.getPosX() - deslocX;
                            posY = cp.getPosY() - deslocY;
                            float raio = (float)cp.getRaio();
                            int densidade = (int)cp.getDensidade();
                            if (densidade < 0)
                            {
                                densidade = 0;
                            }
                            else if (densidade > 255)
                            {
                                densidade = 255;
                            }

                            g.DrawEllipse(new Pen(Color.FromArgb(densidade, 0, 0)),
                                (float)(posX - raio) / prop,
                                (float)(posY - raio) / prop,
                                (float)(raio * 2) / prop,
                                (float)(raio * 2) / prop);

                            // Desenha vetores de força para visualização
                            g.DrawLine(new Pen(Color.Blue),
                                (float)posX / prop,
                                (float)posY / prop,
                                (float)(posX + (cp.getForcaX() * 50)) / prop,
                                (float)posY / prop);
                            g.DrawLine(new Pen(Color.Blue),
                                (float)posX / prop,
                                (float)posY / prop,
                                (float)posX / prop,
                                (float)(posY + (cp.getForcaY() * 50)) / prop);
                        }
                    }
                }
            }
        }

        private void btn_grava_Click(object sender, EventArgs e)
        {
            if (U == null || U.qtdCorp() == 0)
            {
                MessageBox.Show("Não há corpos no Universo a serem salvos", "Atenção");
                return;
            }

            using (SaveFileDialog saveFileDialog1 = new SaveFileDialog())
            {
                saveFileDialog1.Filter = "Arquivos Universo|*.uni|Todos os arquivos|*.*";
                saveFileDialog1.Title = "Salvar arquivo atual";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    GravadorUniverso gravador = new GravadorTexto();
                    // Grava a configuração atual como uma simulação com placeholders
                    gravador.GravarUniverso(U, saveFileDialog1.FileName, 0, 0);
                }
            }
        }

        private void btn_grava_ini_Click(object sender, EventArgs e)
        {
            if (Uinicial == null || Uinicial.qtdCorp() == 0)
            {
                MessageBox.Show("Não há corpos no Universo inicial a serem salvos", "Atenção");
                return;
            }

            using (SaveFileDialog saveFileDialog1 = new SaveFileDialog())
            {
                saveFileDialog1.Filter = "Arquivos Universo|*.uni|Todos os arquivos|*.*";
                saveFileDialog1.Title = "Salvar arquivo inicial";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    GravadorUniverso gravador = new GravadorTexto();
                    // Grava a configuração inicial do universo
                    gravador.GravarUniversoInicial(Uinicial, saveFileDialog1.FileName);
                }
            }
        }

        private void btn_carrega_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog1 = new OpenFileDialog())
            {
                openFileDialog1.Filter = "Arquivos Universo|*.uni|Todos os arquivos|*.*";
                openFileDialog1.Title = "Abrir arquivo";
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    GravadorUniverso gravador = new GravadorTexto();
                    // Carrega a configuração inicial do universo
                    U = gravador.CarregarUniversoInicial(openFileDialog1.FileName);
                    progressBar1.Value = 0;
                    Uinicial = new Universo();
                    Uinicial.copiaUniverso(U);
                    Form1.ActiveForm?.Refresh();
                }
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            // Evento vazio, pode ser usado para ações futuras se necessário
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Inicialização do formulário, pode ser expandida se necessário
        }

        private void btn_carregaSimulacao_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog1 = new OpenFileDialog())
            {
                openFileDialog1.Filter = "Arquivos Universo|*.uni|Todos os arquivos|*.*";
                openFileDialog1.Title = "Abrir arquivo";
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    GravadorUniverso gravador = new GravadorTexto();
                    int numInteracOut, numTempoInteracOut;
                    // Carrega uma simulação completa com número de iterações e tempo
                    U = gravador.CarregarSimulacao(openFileDialog1.FileName, out numInteracOut, out numTempoInteracOut);
                    qtdCorpos.Text = U.qtdCorp().ToString();
                    qtdInterac.Text = numInteracOut.ToString();
                    progressBar1.Maximum = (numInteracOut / 10) + 1;
                    progressBar1.Value = 0;
                    Uinicial = new Universo();
                    Uinicial.copiaUniverso(U);
                    Form1.ActiveForm?.Refresh();
                }
            }
        }
    }
}