using System;
using System.Collections.Generic;
using System.Text;

namespace RobotSpider.Domain
{
    public interface IOrientation
    {
        IOrientation TurnLeft();
        IOrientation TurnRight();
        (int dx, int dy) MoveVector();
        string Name { get; }


    }
}
