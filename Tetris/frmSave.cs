using System;
using System.IO;
using System.Windows.Forms;

namespace Tetris
{
    public partial class frmSave : Form
    {
        public string FileName = string.Empty;
        public int Score = 0;
        public const int BLOCKSIZE = 20;
        public const int ROWS = 30;
        public const int COLS = 20;
        public Brick ActiveBrick = null;
        public Brick NextBrick = null;
        public Block[,] Blocks = new Block[COLS, ROWS];

        public frmSave()
        {
            InitializeComponent();
        }

        private void FrmSave_Load(object sender, EventArgs e)
        {
            txtName.Text = FileName;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string path = Path.GetDirectoryName(Application.ExecutablePath) + "\\" + txtName.Text + ".tetris";
            if (File.Exists(path))
            {
                if (MessageBox.Show("Do you want to replace " + txtName.Text + "?", "Replace", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    SaveGame(path);
                    DialogResult = DialogResult.Yes;
                }
            }
            else
            {
                SaveGame(path);
                DialogResult = DialogResult.Yes;
            }
        }

        private void BtnDontSave_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.No;
            this.Close();
        }

        public void SaveGame(string path)
        {
            using (BinaryWriter b = new BinaryWriter(File.Open(path, FileMode.Create)))
            {
                b.Write(Score);

                if (ActiveBrick != null)
                {
                    b.Write(GetNewBrickType(ActiveBrick));
                    b.Write(ActiveBrick.Position.X);
                    b.Write(ActiveBrick.Position.Y);
                    for (int i = 0; i < 4; i++)
                    {
                        for (int j = 0; j < 4; j++)
                        {
                            b.Write(ActiveBrick.Blocks[i, j]);
                        }
                    }
                }
                else
                {
                    b.Write(-1);
                    b.Write(-1);
                    b.Write(-1);
                    for (int i = 0; i < 4; i++)
                    {
                        for (int j = 0; j < 4; j++)
                        {
                            b.Write(false);
                        }
                    }
                }

                if (NextBrick != null)
                {
                    b.Write(GetNewBrickType(NextBrick));
                    b.Write(NextBrick.Position.X);
                    b.Write(NextBrick.Position.Y);
                    for (int i = 0; i < 4; i++)
                    {
                        for (int j = 0; j < 4; j++)
                        {
                            b.Write(NextBrick.Blocks[i, j]);
                        }
                    }
                }
                else
                {
                    b.Write(-1);
                    b.Write(-1);
                    b.Write(-1);
                    for (int i = 0; i < 4; i++)
                    {
                        for (int j = 0; j < 4; j++)
                        {
                            b.Write(false);
                        }
                    }
                }

                for (int y = 0; y < ROWS; y++)
                {
                    for (int x = 0; x < COLS; x++)
                    {
                        if (Blocks[x, y] == null)
                        {
                            b.Write(-1);
                            b.Write(-1);
                        }
                        else
                        {
                            b.Write(Blocks[x, y].Color1.ToArgb());
                            b.Write(Blocks[x, y].FillColor.ToArgb());
                        }
                    }
                }
            }
        }

        private int GetNewBrickType(Brick brick)
        {
            if (brick.GetType() == typeof(BrickBox))
                return 0;
            else if (brick.GetType() == typeof(BrickI))
                return 1;
            else if (brick.GetType() == typeof(BrickL1))
                return 2;
            else if (brick.GetType() == typeof(BrickL2))
                return 3;
            else if (brick.GetType() == typeof(BrickS1))
                return 4;
            else if (brick.GetType() == typeof(BrickS2))
                return 5;
            else if (brick.GetType() == typeof(BrickT))
                return 6;
            return 0;
        }
    }
}
