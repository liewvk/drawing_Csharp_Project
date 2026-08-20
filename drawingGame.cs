using System;
using System.Drawing;
using System.Windows.Forms;

namespace drawing_Csharp_Project
{
    public partial class drawingGame : Form
    {
        // Player
        int playerX = 350;
        int playerY = 350;
        int playerSize = 50;
        int playerSpeed = 10;

        // Enemy
        int enemyX = 350;
        int enemyY = 50;
        int enemySize = 50;
        int enemySpeed = 5;

        // Game information
        int score = 0;
        int lives = 3;

        bool gameOver = false;

        Random rand = new Random();

        // Create the timer
       

        public drawingGame()
        {
            InitializeComponent();

            // Form settings
            this.ClientSize = new Size(800, 600);
            this.BackColor = Color.Black;

            // Allows the form to receive keyboard input
            this.KeyPreview = true;

            // Reduces flickering
            this.DoubleBuffered = true;

            // Connect keyboard event
            this.KeyDown += drawingGame_KeyDown;

            // Configure timer
            gameTimer.Interval = 30;
            gameTimer.Tick += gameTimer_Tick;

            // Start game
            gameTimer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics graphics = e.Graphics;

            // Background
            graphics.Clear(Color.Black);

            // Player
            graphics.FillRectangle(
                Brushes.Blue,
                playerX,
                playerY,
                playerSize,
                playerSize);

            // Enemy
            graphics.FillEllipse(
                Brushes.Red,
                enemyX,
                enemyY,
                enemySize,
                enemySize);

            // Score and lives
            using Font gameFont =
                new Font("Arial", 16, FontStyle.Bold);

            graphics.DrawString(
                "Score: " + score,
                gameFont,
                Brushes.White,
                20,
                20);

            graphics.DrawString(
                "Lives: " + lives,
                gameFont,
                Brushes.White,
                20,
                50);

            // Game over message
            if (gameOver)
            {
                using Font gameOverFont =
                    new Font("Arial", 32, FontStyle.Bold);

                graphics.DrawString(
                    "GAME OVER",
                    gameOverFont,
                    Brushes.Yellow,
                    260,
                    250);

                using Font restartFont =
                    new Font("Arial", 16, FontStyle.Bold);

                graphics.DrawString(
                    "Press ENTER to restart",
                    restartFont,
                    Brushes.White,
                    280,
                    310);
            }
        }

        private void drawingGame_KeyDown(object? sender, KeyEventArgs e)
        {
            if (!gameOver)
            {
                if (e.KeyCode == Keys.Left &&
                    playerX > 0)
                {
                    playerX -= playerSpeed;
                }

                if (e.KeyCode == Keys.Right &&
                    playerX + playerSize < ClientSize.Width)
                {
                    playerX += playerSpeed;
                }

                if (e.KeyCode == Keys.Up &&
                    playerY > 0)
                {
                    playerY -= playerSpeed;
                }

                if (e.KeyCode == Keys.Down &&
                    playerY + playerSize < ClientSize.Height)
                {
                    playerY += playerSpeed;
                }
            }

            // ENTER only restarts after game over
            if (e.KeyCode == Keys.Enter && gameOver)
            {
                RestartGame();
            }

            Invalidate();
        }

        private void gameTimer_Tick(object? sender, EventArgs e)
        {
            if (!gameOver)
            {
                // Move enemy downward
                enemyY += enemySpeed;

                // Enemy passed bottom of screen
                if (enemyY > ClientSize.Height)
                {
                    score += 10;
                    ResetEnemy();
                }

                // Collision rectangles
                Rectangle playerRect =
                    new Rectangle(
                        playerX,
                        playerY,
                        playerSize,
                        playerSize);

                Rectangle enemyRect =
                    new Rectangle(
                        enemyX,
                        enemyY,
                        enemySize,
                        enemySize);

                // Check collision
                if (playerRect.IntersectsWith(enemyRect))
                {
                    lives--;

                    ResetEnemy();

                    if (lives <= 0)
                    {
                        gameOver = true;
                        gameTimer.Stop();
                    }
                }

                // Redraw form
                Invalidate();
            }
        }

        private void ResetEnemy()
        {
            enemyY = 0;

            enemyX = rand.Next(
                0,
                ClientSize.Width - enemySize);
        }

        private void RestartGame()
        {
            score = 0;
            lives = 3;
            gameOver = false;

            playerX =
                (ClientSize.Width - playerSize) / 2;

            playerY =
                ClientSize.Height - playerSize - 50;

            ResetEnemy();

            gameTimer.Start();

            Invalidate();
        }
    }
}