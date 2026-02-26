using System.Drawing;

namespace Tetris
{
    public class BrickS1 : Brick
    {
        private bool[,] _Blocks = new bool[4, 4] { { false, false, false, false }, { false, true, true, false }, { true, true, false, false }, { false, false, false, false } };

        public BrickS1()
        {

        }

        public BrickS1(BrickS1 brick)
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
                return Color.Purple;
            }
        }

        public Color Color1
        {
            get
            {
                return  Color.FromArgb(192, 0, 192);
            }
        }

        public Color Color2
        {
            get
            {
                return Color.FromArgb(64, 0, 64);
            }
        }

        public Point Position { get; set; }

        public void RotateClockwise()
        {
            _Blocks = BrickActions.RotateClockwise(_Blocks);
        }

        public void RotateCounterClock()
        {
            _Blocks = BrickActions.RotateCounterClock(_Blocks);
        }

        public Brick GetClone()
        {
            return new BrickS1(this);
        }
    }
}
