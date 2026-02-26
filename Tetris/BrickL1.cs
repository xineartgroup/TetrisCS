using System.Drawing;

namespace Tetris
{
    public class BrickL1 : Brick
    {
        private bool[,] _Blocks = new bool[4, 4] { { false, false, false, false }, { false, false, true, false }, { true, true, true, false }, { false, false, false, false } };

        public BrickL1()
        {

        }

        public BrickL1(BrickL1 brick)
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
                return Color.Green;
            }
        }

        public Color Color1
        {
            get
            {
                return Color.LightGreen;
            }
        }

        public Color Color2
        {
            get
            {
                return Color.DarkGreen;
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
            return new BrickL1(this);
        }
    }
}
