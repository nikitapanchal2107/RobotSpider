using System;
using System.Collections.Generic;
using System.Text;

namespace RobotSpider.Domain
{
    

    public class TurnLeftCommand : ICommand
    {
        public void Execute(Spider spider, IGrid grid) => spider.TurnLeft();
    }

    public class TurnRightCommand : ICommand
    {
        public void Execute(Spider spider, IGrid grid) => spider.TurnRight();
    }

    public class MoveForwardCommand : ICommand
    {
        public void Execute(Spider spider, IGrid grid) => spider.MoveForward(grid);
    }

}
