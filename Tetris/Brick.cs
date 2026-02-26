using System.Drawing;

namespace Tetris
{
    public interface Brick
    {
        bool[,] Blocks { get; }

        Point Position { get; set; }

        Color FillColor { get; }

        Color Color1 { get; }

        Color Color2 { get; }

        void RotateClockwise();

        void RotateCounterClock();

        Brick GetClone();
    }
}
