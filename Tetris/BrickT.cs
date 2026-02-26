using System.Drawing;

namespace Tetris
{
    public class BrickT : Brick
    {
        private bool[,] _Blocks = new bool[4, 4] { { false, false, false, false }, { false, false, true, false }, { false, true , true, true }, { false, false, false, false } };

        public BrickT()
        {

        }

        public BrickT(BrickT brick)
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
                return Color.Yellow;
            }
        }

        public Color Color1
        {
            get
            {
                return Color.LightYellow;
            }
        }

        public Color Color2
        {
            get
            {
                return Color.DarkOrange;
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
            return new BrickT(this);
        }
    }
}
