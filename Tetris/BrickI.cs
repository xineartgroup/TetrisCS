using System.Drawing;

namespace Tetris
{
    public class BrickI : Brick
    {
        private bool[,] _Blocks = new bool[4, 4] { { false, false, false, false }, { false, false, false, false }, { true, true , true, true }, { false, false, false, false } };

        public BrickI()
        {

        }

        public BrickI(BrickI brick)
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
                return Color.LightBlue;
            }
        }

        public Color Color1
        {
            get
            {
                return Color.White;
            }
        }

        public Color Color2
        {
            get
            {
                return Color.Blue;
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
            return new BrickI(this);
        }
    }
}
