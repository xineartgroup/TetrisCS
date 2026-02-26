using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Tetris
{
    public partial class FrmTetris : Form
    {
        private bool looping = true;
        private bool HasLanded = false;
        private bool GameOver = false;
        private bool CounterClockwiseRotation = false;
        private bool paused = false;
        private DateTime time = DateTime.Now;
        private DateTime timeFPS = DateTime.Now;
        private int fps = 0;
        private int leftRight = 0;
        private int upDown = 0;
        private int nSpeed = 4;
        private int tSpeed = 1;
        private int score = 0;
        private const int BLOCKSIZE = 20;
        private const int ROWS = 30;
        private const int COLS = 20;
        private Brick activeBrick = null;
        private Brick nextBrick = null;
        private Block[,] Blocks = new Block[COLS, ROWS];
        private readonly frmSettings frmS = new frmSettings();

        public FrmTetris()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            frmS.Speed = nSpeed >= 10 ? tSpeed : nSpeed;
            if (frmS.ShowDialog() == DialogResult.OK)
            {
                nSpeed = frmS.Speed;
                CounterClockwiseRotation = frmS.CounterClockwiseRotation;
                score = frmS.Score;
            }

            frmSettings.NextType = new Random().Next(0, 7);

            canvas.Width = COLS * BLOCKSIZE;
            canvas.Height = ROWS * BLOCKSIZE;

            canvasNext.Width = 4 * BLOCKSIZE;
            canvasNext.Height = 4 * BLOCKSIZE;

            if (frmS.ActiveBrick != null)
            {
                activeBrick = frmS.ActiveBrick;
                nextBrick = frmS.NextBrick;
            }
            else
            {
                NewBrick();
            }

            Blocks = frmS.Blocks;

            tSpeed = nSpeed;

            time = DateTime.Now;

            Text = string.IsNullOrWhiteSpace(frmS.FileName) ? "Tetris" : "Tetris - " + frmS.FileName;
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            while (looping)
            {
                if (!paused)
                {
                    canvas.Image = new Bitmap(canvas.Width, canvas.Height);
                    canvasNext.Image = new Bitmap(canvasNext.Width, canvasNext.Height);

                    upDown = 0;
                    lblSpeed.Text = nSpeed.ToString();
                    lblScore.Text = score.ToString();

                    if ((DateTime.Now - time).TotalMilliseconds >= (1000 / nSpeed))
                    {
                        time = DateTime.Now;
                        upDown = 1;

                        if (HasLanded)
                        {
                            PlaceBrick();
                            CheckCompleteness();
                            NewBrick();
                        }

                        //CheckMovement();
                    }

                    CheckMovement();
                    Draw();
                    DrawNext();

                    leftRight = 0;

                    fps++;
                    if ((DateTime.Now - timeFPS).TotalMilliseconds >= 1000)
                    {
                        lblFPS.Text = fps.ToString();
                        timeFPS = DateTime.Now;
                        fps = 0;
                    }

                    if (GameOver)
                    {
                        GameOver = false;
                        MessageBox.Show(string.Format(@"Game Over!!!

Score: {0}", score.ToString()));
                        ClearBlocks();
                        Form1_Load(sender, e);
                    }
                }

                Application.DoEvents();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            frmSave frm = new frmSave
            {
                Score = score,
                Blocks = Blocks,
                ActiveBrick = activeBrick,
                NextBrick = nextBrick,
                FileName = frmS.FileName
            };

            DialogResult diagResult = MessageBox.Show("Save Game?", "Save", MessageBoxButtons.YesNoCancel);

            if (diagResult == DialogResult.Yes)
            {
                if (string.IsNullOrEmpty(frmS.FileName))
                {
                    diagResult = frm.ShowDialog();
                }
                else
                {
                    frm.SaveGame(Path.GetDirectoryName(Application.ExecutablePath) + "\\" + frmS.FileName + ".tetris");
                }

                MessageBox.Show("Game Saved");
            }

            if (diagResult == DialogResult.Yes)
            {
                looping = false;
            }
            else if (diagResult == DialogResult.No)
            {
                looping = false;
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void NewBrick()
        {
            activeBrick = BrickActions.GetNewBrick(frmSettings.NextType);
            activeBrick.Position = new Point(8, 0);
            frmSettings.NextType = new Random().Next(0, 7);
            nextBrick = BrickActions.GetNewBrick(frmSettings.NextType);
        }

        private void PlaceBrick()
        {
            for (int y = 0; y < ROWS; y++)
            {
                for (int x = 0; x < COLS; x++)
                {
                    if (x >= activeBrick.Position.X && x < activeBrick.Position.X + 4 &&
                        y >= activeBrick.Position.Y && y < activeBrick.Position.Y + 4)
                    {
                        if (activeBrick.Blocks[x - activeBrick.Position.X, y - activeBrick.Position.Y])
                        {
                            Block block = new Block
                            {
                                FillColor = activeBrick.FillColor,
                                Color1 = activeBrick.Color1,
                                Color2 = activeBrick.Color2
                            };
                            Blocks[x, y] = block;
                        }
                    }
                }
            }
        }

        private void ClearBlocks()
        {
            for (int y = 0; y < ROWS; y++)
            {
                for (int x = 0; x < COLS; x++)
                {
                    if (Blocks[x, y] != null)
                    {
                        Blocks[x, y] = null;
                    }
                }
            }
        }

        private void CheckCompleteness()
        {
            int numberAtATime = 0;
            for (int y = 0; y < ROWS; y++)
            {
                int n = COLS;
                for (int x = 0; x < COLS; x++)
                {
                    n--;
                    if (Blocks[x, y] == null)
                    {
                        break;
                    }
                }
                if (n == 0)
                {
                    for (int x = 0; x < COLS; x++)
                    {
                        if (Blocks[x, y] != null)
                        {
                            Blocks[x, y] = null;
                        }
                    }
                    numberAtATime++;
                    score += 100;
                    MoveHigherDown(y);
                }
            }
            if (numberAtATime == 4)
                score += 600;
        }

        private void MoveHigherDown(int row)
        {
            for (int y = row; y > 0; y--)
            {
                for (int x = 0; x < COLS; x++)
                {
                    Blocks[x, y] = Blocks[x, y - 1]?.Clone();
                }
            }

            for (int x = 0; x < COLS; x++)
            {
                Blocks[x, 0] = null;
            }
        }

        private void CheckMovement()
        {
            HasLanded = false;

            if (IsBlocksBelowOccupied())
            {
                if (leftRight > 0)
                {
                    if (!IsBlocksToRightOccupied())
                        activeBrick.Position = new Point(activeBrick.Position.X + leftRight, activeBrick.Position.Y);
                }
                else if (leftRight < 0)
                {
                    if (!IsBlocksToLeftOccupied())
                        activeBrick.Position = new Point(activeBrick.Position.X + leftRight, activeBrick.Position.Y);
                }
                HasLanded = true;
                if (activeBrick.Position.Y <= 1)
                {
                    GameOver = true;
                }
                lblArrowRight.ForeColor = Color.Black;
                lblArrowLeft.ForeColor = Color.Black;
                lblArrowBottom.ForeColor = Color.Black;
                lblArrowTop.ForeColor = Color.Black;
            }
            else
            {
                if (leftRight > 0)
                {
                    lblArrowRight.ForeColor = Color.Red;
                    lblArrowLeft.ForeColor = Color.Black;
                    lblArrowBottom.ForeColor = Color.Black;
                    lblArrowTop.ForeColor = Color.Black;
                    if (IsBlocksToRightOccupied())
                    {
                        activeBrick.Position = new Point(activeBrick.Position.X, activeBrick.Position.Y + upDown);
                    }
                    else
                    {
                        activeBrick.Position = new Point(activeBrick.Position.X + leftRight, activeBrick.Position.Y + upDown);
                    }
                }
                else if (leftRight < 0)
                {
                    lblArrowRight.ForeColor = Color.Black;
                    lblArrowLeft.ForeColor = Color.Red;
                    lblArrowBottom.ForeColor = Color.Black;
                    lblArrowTop.ForeColor = Color.Black;
                    if (IsBlocksToLeftOccupied())
                    {
                        activeBrick.Position = new Point(activeBrick.Position.X, activeBrick.Position.Y + upDown);
                    }
                    else
                    {
                        activeBrick.Position = new Point(activeBrick.Position.X + leftRight, activeBrick.Position.Y + upDown);
                    }
                }
                else
                {
                    if (nSpeed > tSpeed)
                    {
                        lblArrowRight.ForeColor = Color.Black;
                        lblArrowLeft.ForeColor = Color.Black;
                        lblArrowBottom.ForeColor = Color.Red;
                        lblArrowTop.ForeColor = Color.Black;
                    }
                    else
                    {
                        lblArrowRight.ForeColor = Color.Black;
                        lblArrowLeft.ForeColor = Color.Black;
                        lblArrowBottom.ForeColor = Color.Black;
                        lblArrowTop.ForeColor = Color.Black;
                    }
                    activeBrick.Position = new Point(activeBrick.Position.X + leftRight, activeBrick.Position.Y + upDown);
                }
            }
        }

        public void Draw()
        {
            if (canvas.Image != null)
            {
                Graphics g = Graphics.FromImage(canvas.Image);

                for (int y = 0; y < ROWS; y++)
                {
                    for (int x = 0; x < COLS; x++)
                    {
                        if (x >= activeBrick.Position.X && x < activeBrick.Position.X + 4 &&
                            y >= activeBrick.Position.Y && y < activeBrick.Position.Y + 4)
                        {
                            if (activeBrick.Blocks[x - activeBrick.Position.X, y - activeBrick.Position.Y])
                            {
                                Brush brush = new SolidBrush(activeBrick.FillColor);
                                Pen pen1 = new Pen(activeBrick.Color1, 1);
                                Pen pen2 = new Pen(activeBrick.Color2, 1);
                                g.FillRectangle(brush, new Rectangle(x * BLOCKSIZE, y * BLOCKSIZE, BLOCKSIZE, BLOCKSIZE));
                                //g.DrawRectangle(pen, new Rectangle(x * BLOCKSIZE, y * BLOCKSIZE, BLOCKSIZE, BLOCKSIZE));
                                g.DrawLines(pen1, new Point[] { new Point(x * BLOCKSIZE + 2, y * BLOCKSIZE + 2), new Point(x * BLOCKSIZE + BLOCKSIZE - 2, y * BLOCKSIZE + 2), new Point(x * BLOCKSIZE + BLOCKSIZE - 2, y * BLOCKSIZE + BLOCKSIZE - 2) });
                                g.DrawLines(pen2, new Point[] { new Point(x * BLOCKSIZE + 2, y * BLOCKSIZE + 2), new Point(x * BLOCKSIZE + 2, y * BLOCKSIZE + BLOCKSIZE - 2), new Point(x * BLOCKSIZE + BLOCKSIZE - 2, y * BLOCKSIZE + BLOCKSIZE - 2) });
                            }
                            else if (Blocks[x, y] != null)
                            {
                                Brush brush = new SolidBrush(Blocks[x, y].FillColor);
                                Pen pen1 = new Pen(Blocks[x, y].Color1, 1);
                                Pen pen2 = new Pen(Blocks[x, y].Color1, 1);
                                g.FillRectangle(brush, new Rectangle(x * BLOCKSIZE, y * BLOCKSIZE, BLOCKSIZE, BLOCKSIZE));
                                //g.DrawRectangle(pen, new Rectangle(x * BLOCKSIZE, y * BLOCKSIZE, BLOCKSIZE, BLOCKSIZE));
                                g.DrawLines(pen1, new Point[] { new Point(x * BLOCKSIZE + 2, y * BLOCKSIZE + 2), new Point(x * BLOCKSIZE + BLOCKSIZE - 2, y * BLOCKSIZE + 2), new Point(x * BLOCKSIZE + BLOCKSIZE - 2, y * BLOCKSIZE + BLOCKSIZE - 2) });
                                g.DrawLines(pen2, new Point[] { new Point(x * BLOCKSIZE + 2, y * BLOCKSIZE + 2), new Point(x * BLOCKSIZE + 2, y * BLOCKSIZE + BLOCKSIZE - 2), new Point(x * BLOCKSIZE + BLOCKSIZE - 2, y * BLOCKSIZE + BLOCKSIZE - 2) });
                            }
                            else
                            {
                                g.FillRectangle(Brushes.Gray, new Rectangle(x * BLOCKSIZE, y * BLOCKSIZE, BLOCKSIZE, BLOCKSIZE));
                                g.DrawRectangle(Pens.LightGray, new Rectangle(x * BLOCKSIZE, y * BLOCKSIZE, BLOCKSIZE, BLOCKSIZE));
                            }
                        }
                        else if (Blocks[x, y] != null)
                        {
                            Brush brush = new SolidBrush(Blocks[x, y].FillColor);
                            Pen pen1 = new Pen(Blocks[x, y].Color1, 1);
                            Pen pen2 = new Pen(Blocks[x, y].Color2, 1);
                            g.FillRectangle(brush, new Rectangle(x * BLOCKSIZE, y * BLOCKSIZE, BLOCKSIZE, BLOCKSIZE));
                            //g.DrawRectangle(pen, new Rectangle(x * BLOCKSIZE, y * BLOCKSIZE, BLOCKSIZE, BLOCKSIZE));
                            g.DrawLines(pen1, new Point[] { new Point(x * BLOCKSIZE + 2, y * BLOCKSIZE + 2), new Point(x * BLOCKSIZE + BLOCKSIZE - 2, y * BLOCKSIZE + 2), new Point(x * BLOCKSIZE + BLOCKSIZE - 2, y * BLOCKSIZE + BLOCKSIZE - 2) });
                            g.DrawLines(pen2, new Point[] { new Point(x * BLOCKSIZE + 2, y * BLOCKSIZE + 2), new Point(x * BLOCKSIZE + 2, y * BLOCKSIZE + BLOCKSIZE - 2), new Point(x * BLOCKSIZE + BLOCKSIZE - 2, y * BLOCKSIZE + BLOCKSIZE - 2) });
                        }
                        else
                        {
                            g.FillRectangle(Brushes.Gray, new Rectangle(x * BLOCKSIZE, y * BLOCKSIZE, BLOCKSIZE, BLOCKSIZE));
                            g.DrawRectangle(Pens.LightGray, new Rectangle(x * BLOCKSIZE, y * BLOCKSIZE, BLOCKSIZE, BLOCKSIZE));
                        }
                    }
                }
            }
        }

        private void DrawNext()
        {
            if (canvasNext.Image != null)
            {
                Graphics g = Graphics.FromImage(canvasNext.Image);

                for (int j = 0; j < 4; j++)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        if (nextBrick.Blocks[i, j])
                        {
                            Brush brush = new SolidBrush(nextBrick.FillColor);
                            Pen pen1 = new Pen(nextBrick.Color1, 1);
                            Pen pen2 = new Pen(nextBrick.Color2, 1);
                            g.FillRectangle(brush, new Rectangle(i * BLOCKSIZE, j * BLOCKSIZE, BLOCKSIZE, BLOCKSIZE));
                            //g.DrawRectangle(pen, new Rectangle(i * BLOCKSIZE, j * BLOCKSIZE, BLOCKSIZE, BLOCKSIZE));
                            g.DrawLines(pen1, new Point[] { new Point(i * BLOCKSIZE + 2, j * BLOCKSIZE + 2), new Point(i * BLOCKSIZE + BLOCKSIZE - 2, j * BLOCKSIZE + 2), new Point(i * BLOCKSIZE + BLOCKSIZE - 2, j * BLOCKSIZE + BLOCKSIZE - 2) });
                            g.DrawLines(pen2, new Point[] { new Point(i * BLOCKSIZE + 2, j * BLOCKSIZE + 2), new Point(i * BLOCKSIZE + 2, j * BLOCKSIZE + BLOCKSIZE - 2), new Point(i * BLOCKSIZE + BLOCKSIZE - 2, j * BLOCKSIZE + BLOCKSIZE - 2) });
                        }
                        else
                        {
                            g.FillRectangle(Brushes.Gray, new Rectangle(i * BLOCKSIZE, j * BLOCKSIZE, BLOCKSIZE, BLOCKSIZE));
                            g.DrawRectangle(Pens.LightGray, new Rectangle(i * BLOCKSIZE, j * BLOCKSIZE, BLOCKSIZE, BLOCKSIZE));
                        }
                    }
                }
            }
        }

        private bool IsBlocksToRightOccupied()
        {
            for (int j = 0; j < 4; j++)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (activeBrick.Blocks[i, j])
                    {
                        int x = activeBrick.Position.X + i + 1;
                        int y = activeBrick.Position.Y + j;
                        if (x < COLS)
                        {
                            if (Blocks[x, y] != null)
                            {
                                return true;
                            }
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool IsBlocksToLeftOccupied()
        {
            for (int j = 0; j < 4; j++)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (activeBrick.Blocks[i, j])
                    {
                        int x = activeBrick.Position.X + i - 1;
                        int y = activeBrick.Position.Y + j;
                        if (x >= 0 && y >= 0 && y < ROWS && x < COLS)
                        {
                            if (Blocks[x, y] != null)
                            {
                                return true;
                            }
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool IsBlocksBelowOccupied()
        {
            for (int j = 0; j < 4; j++)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (activeBrick.Blocks[i, j])
                    {
                        int x = activeBrick.Position.X + i;
                        int y = activeBrick.Position.Y + j + 1;
                        if (x >= 0 && y >= 0 && y < ROWS && x < COLS)
                        {
                            if (Blocks[x, y] != null)
                            {
                                return true;
                            }
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
        
        private void RotateCounterClock()
        {
            activeBrick.RotateCounterClock();
            for (int j = 0; j < 4; j++)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (activeBrick.Blocks[i, j])
                    {
                        int x = activeBrick.Position.X + i;
                        int y = activeBrick.Position.Y + j;
                        if (x >= 0 && x < COLS)
                        {
                            if (Blocks[x, y] != null)
                            {
                                activeBrick.RotateClockwise();
                            }
                        }
                        else
                        {
                            activeBrick.RotateClockwise();
                        }
                    }
                }
            }
        }

        private void RotateClockwise()
        {
            activeBrick.RotateClockwise();
            for (int j = 0; j < 4; j++)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (activeBrick.Blocks[i, j])
                    {
                        int x = activeBrick.Position.X + i;
                        int y = activeBrick.Position.Y + j;
                        if (x >= 0 && x < COLS)
                        {
                            if (Blocks[x, y] != null)
                            {
                                activeBrick.RotateCounterClock();
                            }
                        }
                        else
                        {
                            activeBrick.RotateCounterClock();
                        }
                    }
                }
            }
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 108) //'L'
            {
                RotateCounterClock();
            }
            else if (e.KeyChar == 114) //'R'
            {
                RotateClockwise();
            }
            else if (e.KeyChar == 32) //[Spacebar]
            {
                LblPause_Click(sender, e);
            }
        }

        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Right:
                    leftRight = 1;
                    return true;
                case Keys.Left:
                    leftRight = -1;
                    return true;
                case Keys.Up:
                    lblArrowRight.ForeColor = Color.Black;
                    lblArrowLeft.ForeColor = Color.Black;
                    lblArrowBottom.ForeColor = Color.Black;
                    lblArrowTop.ForeColor = Color.Red;
                    if (CounterClockwiseRotation)
                        RotateCounterClock();
                    else
                        RotateClockwise();
                    return true;
                case Keys.Down:
                    nSpeed = 20;
                    return true;
                case Keys.Shift | Keys.Right:
                case Keys.Shift | Keys.Left:
                case Keys.Shift | Keys.Up:
                case Keys.Shift | Keys.Down:
                    return true;
            }
            return base.IsInputKey(keyData);
        }

        private void FrmTetris_KeyUp(object sender, KeyEventArgs e)
        {
            leftRight = 0;
            nSpeed = tSpeed;
        }
        
        private void LblRestart_Click(object sender, EventArgs e)
        {
            Form1_Load(sender, e);
            if (frmS.DialogResult == DialogResult.OK)
            {
                score = frmS.Score;
                Blocks = frmS.Blocks;
                //activeBrick = frmS.ActiveBrick;
                //nextBrick = frmS.NextBrick;
            }
        }

        private void LblSave_Click(object sender, EventArgs e)
        {
            frmSave frm = new frmSave
            {
                Score = score,
                Blocks = Blocks,
                ActiveBrick = activeBrick,
                NextBrick = nextBrick,
                FileName = frmS.FileName
            };

            if (string.IsNullOrEmpty(frmS.FileName))
            {
                frm.ShowDialog();
            }
            else
            {
                frm.SaveGame(Path.GetDirectoryName(Application.ExecutablePath) + "\\" + frmS.FileName + ".tetris");
            }

            MessageBox.Show("Game Saved");
        }

        private void LblSaveAs_Click(object sender, EventArgs e)
        {
            frmSave frm = new frmSave
            {
                Score = score,
                Blocks = Blocks,
                ActiveBrick = activeBrick,
                NextBrick = nextBrick,
                FileName = frmS.FileName
            };

            frm.ShowDialog();

            MessageBox.Show("Game Saved");
        }

        private void LblPause_Click(object sender, EventArgs e)
        {
            paused = !paused;
            lblPause.Text = paused ? "Resume" : "Pause";
        }
    }
}
