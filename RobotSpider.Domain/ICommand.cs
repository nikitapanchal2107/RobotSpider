using System;
using System.Collections.Generic;
using System.Text;

namespace RobotSpider.Domain
{
    public interface ICommand
    {
        void Execute(Spider robot, IGrid grid);
    }
}
