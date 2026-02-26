using System.Drawing;

namespace Tetris
{
    public class BrickBox : Brick
    {
        private readonly bool[,] _Blocks = new bool[4, 4] { { false, false, false, false }, { false, true, true, false }, { false, true, true, false }, { false, false, false, false } };

        public BrickBox()
        {

        }

        public BrickBox(BrickBox brick)
        {
            Position = brick.Position;
        }

        public bool[,] Blocks
        {
            get
            {
                return _Blocks;
            }
        }

        public Color FillColor
        {
            get
            {
                return Color.Red;
            }
        }

        public Color Color1
        {
            get
            {
                return Color.LightPink;
            }
        }

        public Color Color2
        {
            get
            {
                return Color.DarkRed;
            }
        }

        public Point Position { get; set; }

        public void RotateClockwise()
        {
            bool[,] blocks = new bool[4, 4];
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    blocks[3 - j, i] = _Blocks[i, j];
                }
            }
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    _Blocks[i, j] = blocks[i, j];
                }
            }
        }

        public void RotateCounterClock()
        {
            bool[,] blocks = new bool[4, 4];
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    blocks[j, 3 - i] = _Blocks[i, j];
                }
            }
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    _Blocks[i, j] = blocks[i, j];
                }
            }
        }

        public Brick GetClone()
        {
            return new BrickBox(this);
        }
    }
}
