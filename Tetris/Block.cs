using System.Drawing;

namespace Tetris
{
    public class Block
    {
        public Block()
        {

        }

        public Block(Block block)
        {
            FillColor = block.FillColor;
            Color1 = block.Color1;
            Color2 = block.Color2;
        }

        public Color FillColor = Color.White;

        public Color Color1 = Color.White;

        public Color Color2 = Color.White;

        public Block Clone()
        {
            return new Block(this);
        }
    }
}
