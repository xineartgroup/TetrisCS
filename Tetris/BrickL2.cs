using System.Drawing;

namespace Tetris
{
    public class BrickL2 : Brick
    {
        private bool[,] _Blocks = new bool[4, 4] { { false, false, false, false }, { true, false, false, false }, { true, true, true, false }, { false, false, false, false } };

        public BrickL2()
        {

        }

        public BrickL2(BrickL2 brick)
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
                return Color.Blue;
            }
        }

        public Color Color1
        {
            get
            {
                return Color.LightBlue;
            }
        }

        public Color Color2
        {
            get
            {
                return Color.DarkBlue;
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
            return new BrickL2(this);
        }
    }
}
