using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Tetris
{
    public partial class frmSettings : Form
    {
        public string FileName = string.Empty;
        public bool CounterClockwiseRotation = false;
        public int Speed = 2;
        public int Score = 0;
        public static int NextType = 0;
        public const int BLOCKSIZE = 20;
        public const int ROWS = 30;
        public const int COLS = 20;
        public Brick ActiveBrick = null;
        public Brick NextBrick = null;
        public Block[,] Blocks = new Block[COLS, ROWS];

        public frmSettings()
        {
            InitializeComponent();
        }

        private void frmSettings_Load(object sender, EventArgs e)
        {
            cboGames.Items.Clear();
            nSpeed.Value = Speed <= 10 ? Speed : 10;
            try
            {
                string[] files = Directory.GetFiles(Path.GetDirectoryName(Application.ExecutablePath));
                cboGames.Items.Add("[NEW GAME]");
                foreach (string str in files)
                {
                    string strName = Path.GetFileNameWithoutExtension(str);
                    if (str.EndsWith(".tetris"))
                        cboGames.Items.Add(strName);
                }
                cboGames.SelectedIndex = 0;
                cboUpKey.SelectedIndex = CounterClockwiseRotation ? 1 : 0;
                cboGames.SelectedItem = FileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            Speed = (int)nSpeed.Value;
            CounterClockwiseRotation = (cboUpKey.SelectedIndex == 1);
            if (cboGames.SelectedIndex == 0)
            {
                NewGame();
            }
            else if (cboGames.SelectedItem != null)
            {
                FileName = cboGames.SelectedItem.ToString();
                LoadGame(Path.GetDirectoryName(Application.ExecutablePath) + "\\" + FileName + ".tetris");
            }
            DialogResult = DialogResult.OK;
        }

        private void NewGame()
        {
            //ActiveBrick = BrickActions.GetNewBrick(NextType);
            //ActiveBrick.Position = new Point(8, 0);
            //NextType = new Random().Next(0, 7);
            //NextBrick = BrickActions.GetNewBrick(NextType);

            for (int y = 0; y < ROWS; y++)
            {
                for (int x = 0; x < COLS; x++)
                {
                    Blocks[x, y] = null;
                }
            }
        }

        private void LoadGame(string path)
        {
            using (BinaryReader b = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                Score = b.ReadInt32();

                ActiveBrick = BrickActions.GetNewBrick(b.ReadInt32());
                int xB = b.ReadInt32();
                int yB = b.ReadInt32();

                if (ActiveBrick != null)
                {
                    ActiveBrick.Position = new Point(xB, yB);
                    for (int i = 0; i < 4; i++)
                    {
                        for (int j = 0; j < 4; j++)
                        {
                            ActiveBrick.Blocks[i, j] = b.ReadBoolean();
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < 4; i++)
                    {
                        for (int j = 0; j < 4; j++)
                        {
                            b.ReadBoolean();
                        }
                    }
                }

                NextBrick = BrickActions.GetNewBrick(b.ReadInt32());
                xB = b.ReadInt32();
                yB = b.ReadInt32();

                if (NextBrick != null)
                {
                    NextBrick.Position = new Point(xB, yB);
                    for (int i = 0; i < 4; i++)
                    {
                        for (int j = 0; j < 4; j++)
                        {
                            NextBrick.Blocks[i, j] = b.ReadBoolean();
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < 4; i++)
                    {
                        for (int j = 0; j < 4; j++)
                        {
                            b.ReadBoolean();
                        }
                    }
                }

                for (int y = 0; y < ROWS; y++)
                {
                    for (int x = 0; x < COLS; x++)
                    {
                        int c1 = b.ReadInt32();
                        int c2 = b.ReadInt32();
                        if (c1 != -1 && c2 != -1)
                        {
                            Blocks[x, y] = new Block();
                            Blocks[x, y].Color1 = Color.FromArgb(c1);
                            Blocks[x, y].FillColor = Color.FromArgb(c2);
                        }
                        else
                        {
                            Blocks[x, y] = null;
                        }
                    }
                }
            }
        }
    }
}
