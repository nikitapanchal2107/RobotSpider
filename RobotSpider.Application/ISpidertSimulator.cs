using RobotSpider.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace RobotSpider.Application
{
    public interface ISpidertSimulator
    {
        Spider Run(Spider robot, string instructions);
    }

}
