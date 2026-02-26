namespace Tetris
{
    public static class BrickActions
    {
        public static Brick GetNewBrick(int brickType)
        {
            if (brickType == 0)
                return new BrickBox();
            else if (brickType == 1)
                return new BrickI();
            else if (brickType == 2)
                return new BrickL1();
            else if (brickType == 3)
                return new BrickL2();
            else if (brickType == 4)
                return new BrickS1();
            else if (brickType == 5)
                return new BrickS2();
            else if (brickType == 6)
                return new BrickT();
            return new BrickBox();
        }

        public static bool[,] RotateClockwise(bool[,] _Blocks)
        {
            bool[,] blocks = new bool[4, 4];
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    blocks[3 - j, i] = _Blocks[i, j];
                }
            }
            return blocks;
        }

        public static bool[,] RotateCounterClock(bool[,] _Blocks)
        {
            bool[,] blocks = new bool[4, 4];
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    blocks[j, 3 - i] = _Blocks[i, j];
                }
            }
            return blocks;
        }

        public static bool[,] GetCopy(bool[,] _Blocks)
        {
            bool[,] blocks = new bool[4, 4];
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    blocks[i, j] = _Blocks[i, j];
                }
            }
            return blocks;
        }
    }
}
