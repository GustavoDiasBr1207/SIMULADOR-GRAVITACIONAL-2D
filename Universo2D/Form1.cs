using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Universo
{
    public partial class Form1 : Form
    {
        private Graphics g;
        private Universo U, Uinicial;
        private int numCorpos, numInterac, numTempoInterac;
        private Timer simulationTimer;
        private int currentIteration;

        private GravadorUniverso gravadorAtivo;
        private readonly GravadorTexto gravadorTexto = new GravadorTexto();
        private readonly GravadorMySQL gravadorMySQL = new GravadorMySQL();

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            U = new Universo();
            Uinicial = new Universo();
            simulationTimer = new Timer
            {
                Interval = 20
            };
            simulationTimer.Tick += SimulationTimer_Tick;
            gravadorAtivo = gravadorTexto;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (int.TryParse(qtdCorpos.Text, out numCorpos) &&
                int.TryParse(valXMax.Text, out int xMax) &&
                int.TryParse(valYMax.Text, out int yMax) &&
                int.TryParse(masMin.Text, out int mMin) &&
                int.TryParse(masMax.Text, out int mMax))
            {
                progressBar1.Value = 0;
                // Chama o método 2D para carregar corpos
                U.CarregarCorpos(numCorpos, 0, xMax, 0, yMax, mMin, mMax);
                Uinicial.CopiarUniverso(U);
                qtdCorposAtual.Text = U.QtdCorp.ToString();
                this.Refresh();
            }
            else
            {
                MessageBox.Show("Por favor, insira valores numéricos válidos para todos os campos.", "Erro de Entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(qtdInterac.Text, out numInterac) || !int.TryParse(qtdTempoInterac.Text, out numTempoInterac))
            {
                MessageBox.Show("Insira valores numéricos válidos para interações e tempo.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (U.QtdCorp == 0)
            {
                MessageBox.Show("Nenhum universo carregado para simular.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            progressBar1.Maximum = numInterac;
            progressBar1.Value = 0;
            currentIteration = 0;

            if (radioButton1.Checked)
            {
                simulationTimer.Start();
            }
            else if (radioButton2.Checked)
            {
                for (int i = 0; i < numInterac; i++)
                {
                    U.InteragirCorpos(numTempoInterac);
                    progressBar1.Value = i + 1;
                }
                this.Refresh();
                MessageBox.Show("Simulação concluída!");
            }
        }

        private void SimulationTimer_Tick(object sender, EventArgs e)
        {
            if (currentIteration < numInterac)
            {
                U.InteragirCorpos(numTempoInterac);
                progressBar1.Value = currentIteration + 1;
                this.Refresh();
                currentIteration++;
            }
            else
            {
                simulationTimer.Stop();
                MessageBox.Show("Simulação concluída!");
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs pe)
        {
            if (U == null || U.QtdCorp == 0) return;

            g = pe.Graphics;
            g.Clear(Color.Black); // Limpa a tela para evitar rastros

            // Calcula a área de visualização e a proporção
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            foreach (var cp in U.ListaCorp)
            {
                if (cp.Valido)
                {
                    minX = Math.Min(minX, (float)cp.PosX);
                    minY = Math.Min(minY, (float)cp.PosY);
                    maxX = Math.Max(maxX, (float)cp.PosX);
                    maxY = Math.Max(maxY, (float)cp.PosY);
                }
            }

            float W = this.ClientSize.Width - 50;
            float H = this.ClientSize.Height - 50;
            float rangeX = maxX - minX;
            float rangeY = maxY - minY;

            float prop = 1;
            if (rangeX > W || rangeY > H)
            {
                prop = Math.Max(rangeX / W, rangeY / H);
            }
            if (prop == 0) prop = 1;

            txtProporcao.Text = (1 / prop).ToString("F2");
            qtdCorposAtual.Text = U.QtdCorp.ToString();

            // Desenha os corpos
            foreach (var cp in U.ListaCorp)
            {
                if (cp.Valido)
                {
                    float posX = ((float)(cp.PosX - minX) / prop) + 25;
                    float posY = ((float)(cp.PosY - minY) / prop) + 25;
                    float raio = (float)cp.Raio / prop;
                    if (raio < 1) raio = 1;

                    g.FillEllipse(Brushes.White, posX - raio, posY - raio, raio * 2, raio * 2);
                }
            }
        }

        public void Form1_Load(object sender, EventArgs e) { }

        private void rb_texto_CheckedChanged(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked)
            {
                gravadorAtivo = gravadorTexto;
            }
        }

        private void rb_mysql_CheckedChanged(object sender, EventArgs e)
        {
            // A lógica do MySQL está desabilitada, então este evento não deve ser acionado.
        }

        private void btn_testaMySQL_Click(object sender, EventArgs e)
        {
            // O botão está desabilitado.
        }

        private void btn_grava_Click(object sender, EventArgs e)
        {
            if (U.QtdCorp == 0)
            {
                MessageBox.Show("Não há corpos no Universo a serem salvos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int.TryParse(qtdInterac.Text, out int interac);
            int.TryParse(qtdTempoInterac.Text, out int tempo);

            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Arquivos Universo|*.uni", Title = "Salvar arquivo de simulação" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    gravadorAtivo.GravarUniverso(U, sfd.FileName, interac, tempo);
                }
            }
        }

        private void btn_grava_ini_Click(object sender, EventArgs e)
        {
            if (Uinicial.QtdCorp == 0)
            {
                MessageBox.Show("Não há configuração inicial para salvar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Arquivos Universo|*.uni", Title = "Salvar arquivo inicial" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    gravadorAtivo.GravarUniversoInicial(Uinicial, sfd.FileName);
                }
            }
        }

        private void btn_carrega_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "Arquivos Universo|*.uni", Title = "Abrir arquivo de simulação" })
            {
                if (ofd.ShowDialog() != DialogResult.OK) return;
                
                Universo universoCarregado = gravadorAtivo.CarregarUniverso(ofd.FileName, out int numInteracOut, out int numTempoInteracOut);

                if (universoCarregado != null)
                {
                    U = universoCarregado;
                    Uinicial.CopiarUniverso(U);

                    qtdCorpos.Text = U.QtdCorp.ToString();
                    qtdInterac.Text = numInteracOut.ToString();
                    qtdTempoInterac.Text = numTempoInteracOut.ToString();
                    progressBar1.Value = 0;
                    progressBar1.Maximum = numInteracOut > 0 ? numInteracOut : 100;

                    this.Refresh();
                }
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            // Este evento pode ser deixado vazio ou conter lógica futura.
        }
    }
}