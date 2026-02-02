using RobotSpider.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace RobotSpider.Infrastructure
{
    public class OutputFormatter
    {
        public string Format(Spider spider) =>
        $"{spider.X} {spider.Y} {spider.Orientation.Name}";


    }
}
