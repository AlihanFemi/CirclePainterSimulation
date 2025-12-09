using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace AssignmentB
{
    public partial class Form1 : Form
    {
        private Panel panel1;
        private Button btnStart;
        private Button btnRunTests;
        private RichTextBox txtResults;

        private const int GridW = 50;   // 50 columns
        private const int GridH = 50;   // 50 rows
        private const int CellSize = 10;

        private int circleCount = GridW * GridH; // 2500 circles
        private ConcurrentDictionary<int, bool> painted;
        private PainterSimulator simulation;
        public Form1()
        {
            InitializeComponent();
            Init();
            painted = new ConcurrentDictionary<int, bool>();
            simulation = new PainterSimulator(this, painted, circleCount);
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            painted.Clear();
            panel1.Invalidate();

            int workers = 100; 
            simulation.Start(workers);
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            for (int i = 0; i < circleCount; i++)
            {
                int row = i / GridW;
                int col = i % GridW;

                bool isPainted = painted.ContainsKey(i);

                if (isPainted)
                    g.FillEllipse(Brushes.Green, col * CellSize, row * CellSize, CellSize, CellSize);
                else
                    g.FillEllipse(new SolidBrush(panel1.BackColor), col * CellSize, row * CellSize, CellSize, CellSize);

                g.DrawRectangle(Pens.LightGray, col * CellSize, row * CellSize, CellSize, CellSize);
            }
        }
        public void PaintCircle(int circleIndex)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<int>(PaintCircle), circleIndex);
                return;
            }

            int row = circleIndex / GridW;
            int col = circleIndex % GridW;

            var rect = new Rectangle(col * CellSize, row * CellSize, CellSize, CellSize);
            panel1.Invalidate(rect);
        }
        public void RefreshGrid()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(RefreshGrid));
                return;
            }
            panel1.Invalidate();
        }
        public void AppendResult(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(AppendResult), text);
                return;
            }

            txtResults.AppendText(text + Environment.NewLine);
        }
        public void ClearResults()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ClearResults));
                return;
            }
            txtResults.Clear();
        }
        private async void btnRunTests_Click(object sender, EventArgs e)
        {
            int[] testWorkers = new int[] { 5, 20, 100 };
            await simulation.RunAllTestsAsync(testWorkers);
        }
        private void Init()
        {
            this.Text = "Circle Painter Simulation";
            this.ClientSize = new Size(600, 650);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Panel for grid
            panel1 = new Panel();
            panel1.Location = new Point(10, 10);
            panel1.Size = new Size(GridW * CellSize, GridH * CellSize);
            panel1.Paint += panel1_Paint;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(panel1);

            // Start button
            btnStart = new Button();
            btnStart.Text = "Start";
            btnStart.Location = new Point(10, panel1.Bottom + 10);
            btnStart.Click += btnStart_Click;
            this.Controls.Add(btnStart);

            // Run Tests button
            btnRunTests = new Button();
            btnRunTests.Text = "Run Tests";
            btnRunTests.Location = new Point(btnStart.Right + 10, panel1.Bottom + 10);
            btnRunTests.Click += btnRunTests_Click;
            this.Controls.Add(btnRunTests);

            // RichTextBox for results
            txtResults = new RichTextBox();
            txtResults.Location = new Point(10, btnStart.Bottom + 10);
            txtResults.Size = new Size(580, 150);
            txtResults.ReadOnly = true;
            txtResults.ScrollBars = RichTextBoxScrollBars.Vertical;
            this.Controls.Add(txtResults);
        }
    }
}
