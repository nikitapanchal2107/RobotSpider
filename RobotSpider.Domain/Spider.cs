using System;
using System.Collections.Generic;
using System.Text;

namespace RobotSpider.Domain
{
    public class Spider
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public IOrientation Orientation { get; private set; }

        public Spider(int x, int y, IOrientation orientation)
        {
            X = x;
            Y = y;
            Orientation = orientation;
        }

        public void TurnLeft() => Orientation = Orientation.TurnLeft();
        public void TurnRight() => Orientation = Orientation.TurnRight();

        public void MoveForward(IGrid grid)
        {
            var (dx, dy) = Orientation.MoveVector();
            var newX = X + dx;
            var newY = Y + dy;

            if (grid.IsInside(newX, newY))
            {
                X = newX;
                Y = newY;
            }
        }


    }
}
