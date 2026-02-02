namespace RobotSpider.Domain
{
    public class WallGrid : IGrid
    {
        private readonly int _maxX;
        private readonly int _maxY;

        public WallGrid(int maxX, int maxY)
        {
            _maxX = maxX;
            _maxY = maxY;
        }

        public bool IsInside(int x, int y) =>
            x >= 0 && y >= 0 && x <= _maxX && y <= _maxY;
    }

}
