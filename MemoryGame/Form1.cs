using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MemoryGame
{
    public partial class Form1 : Form
    {
        private TableLayoutPanel tableLayout;
        private Label labelPoints;
        private Label labelTime;
        private Button buttonReset;

        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Timer flipBackTimer;

        private int elapsedTime;
        private int points;

        private PictureBox firstCard;
        private PictureBox secondCard;

        private List<Color> colors;

        public Form1()
        {
            Text = "Memory Game";
            Width = 600;
            Height = 700;

            this.Resize += Form1_Resize;

            InitGame();
        }

        private void InitGame()
        {
            elapsedTime = 0;
            points = 0;
            firstCard = null;
            secondCard = null;

            Controls.Clear();

            // G³ówny layout
            TableLayoutPanel mainTable = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1
            };
            mainTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 100)); // panel górny
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100));  // plansza
            Controls.Add(mainTable);

            // Panel górny
            Panel topPanel = new Panel()
            {
                Dock = DockStyle.Fill
            };
            mainTable.Controls.Add(topPanel, 0, 0);

            labelPoints = new Label()
            {
                Text = "Punkty: 0",
                Font = new Font("Arial", 14, FontStyle.Bold),
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top
            };
            topPanel.Controls.Add(labelPoints);

            labelTime = new Label()
            {
                Text = "Czas: 0s",
                Font = new Font("Arial", 14, FontStyle.Bold),
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top
            };
            topPanel.Controls.Add(labelTime);

            buttonReset = new Button()
            {
                Text = "Reset",
                Height = 30,
                Dock = DockStyle.Top
            };
            buttonReset.Click += (s, e) => InitGame();
            topPanel.Controls.Add(buttonReset);

            // Plansza
            tableLayout = new TableLayoutPanel()
            {
                RowCount = 4,
                ColumnCount = 4,
                Dock = DockStyle.Fill,
                BackColor = Color.LightGray
            };

            for (int i = 0; i < 4; i++)
            {
                tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
                tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            }
            mainTable.Controls.Add(tableLayout, 0, 1);

            // Lista kolorów
            colors = new List<Color>()
            {
                Color.Red, Color.Red,
                Color.Blue, Color.Blue,
                Color.Green, Color.Green,
                Color.Yellow, Color.Yellow,
                Color.Orange, Color.Orange,
                Color.Purple, Color.Purple,
                Color.Brown, Color.Brown,
                Color.Pink, Color.Pink
            };

            Random rnd = new Random();
            colors = colors.OrderBy(c => rnd.Next()).ToList();

            int index = 0;
            for (int r = 0; r < 4; r++)
            {
                for (int c = 0; c < 4; c++)
                {
                    PictureBox pb = new PictureBox()
                    {
                        BackColor = Color.Gray,
                        Dock = DockStyle.Fill,
                        Margin = new Padding(5),
                        Tag = colors[index],
                        BorderStyle = BorderStyle.FixedSingle,
                        SizeMode = PictureBoxSizeMode.StretchImage
                    };
                    pb.Click += Card_Click;
                    tableLayout.Controls.Add(pb, c, r);
                    index++;
                }
            }

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += (s, e) =>
            {
                elapsedTime++;
                labelTime.Text = $"Czas: {elapsedTime}s";
            };
            gameTimer.Start();

            flipBackTimer = new System.Windows.Forms.Timer();
            flipBackTimer.Interval = 1000;
            flipBackTimer.Tick += FlipBackTimer_Tick;
        }

        private void Card_Click(object sender, EventArgs e)
        {
            if (flipBackTimer.Enabled) return;

            PictureBox clickedCard = sender as PictureBox;
            if (clickedCard == null || clickedCard.BackColor != Color.Gray) return;

            clickedCard.BackColor = (Color)clickedCard.Tag;

            if (firstCard == null)
            {
                firstCard = clickedCard;
                return;
            }

            secondCard = clickedCard;

            if ((Color)firstCard.Tag == (Color)secondCard.Tag)
            {
                points++;
                labelPoints.Text = $"Punkty: {points}";
                firstCard.Enabled = false;
                secondCard.Enabled = false;
                firstCard = null;
                secondCard = null;

                if (points == 8)
                {
                    gameTimer.Stop();
                    MessageBox.Show($"Koniec gry!\nWynik: {points} punktów\nCzas: {elapsedTime} s", "MemoryGame");
                }
            }
            else
            {
                flipBackTimer.Start();
            }
        }

        private void FlipBackTimer_Tick(object sender, EventArgs e)
        {
            flipBackTimer.Stop();
            if (firstCard != null) firstCard.BackColor = Color.Gray;
            if (secondCard != null) secondCard.BackColor = Color.Gray;
            firstCard = null;
            secondCard = null;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (tableLayout == null) return;

            int size = Math.Min(tableLayout.Width / 4, tableLayout.Height / 4);

            foreach (Control ctrl in tableLayout.Controls)
            {
                ctrl.Width = size;
                ctrl.Height = size;
            }
        }
    }
}
