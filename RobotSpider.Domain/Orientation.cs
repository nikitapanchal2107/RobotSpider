using System;
using System.Collections.Generic;
using System.Text;

namespace RobotSpider.Domain
{
    public class Up : IOrientation
    {
        public IOrientation TurnLeft() => new Left();
        public IOrientation TurnRight() => new Right();
        public (int dx, int dy) MoveVector() => (0, 1);
        public string Name => "Up";
    }

    public class Down : IOrientation
    {
        public IOrientation TurnLeft() => new Right();
        public IOrientation TurnRight() => new Left();
        public (int dx, int dy) MoveVector() => (0, -1);
        public string Name => "Down";
    }

    public class Left : IOrientation
    {
        public IOrientation TurnLeft() => new Down();
        public IOrientation TurnRight() => new Up();
        public (int dx, int dy) MoveVector() => (-1, 0);
        public string Name => "Left";
    }

    public class Right : IOrientation
    {
        public IOrientation TurnLeft() => new Up();
        public IOrientation TurnRight() => new Down();
        public (int dx, int dy) MoveVector() => (1, 0);
        public string Name => "Right";
    }


}
