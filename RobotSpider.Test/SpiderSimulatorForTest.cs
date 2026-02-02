using RobotSpider.Application;
using RobotSpider.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace RobotSpider.Test
{
    public class SpiderSimulatorForTest : SpiderSimulator
    {
        private readonly Dictionary<char, ICommand> _testCommands;

        public SpiderSimulatorForTest(IGrid grid, params (char key, ICommand cmd)[] commands)
            : base(grid)
        {
            _testCommands = commands.ToDictionary(c => c.key, c => c.cmd);
        }

        public override Spider Run(Spider spider, string instructions)
        {
            foreach (var c in instructions)
            {
                if (_testCommands.TryGetValue(c, out var command))
                    command.Execute(spider, Grid);
            }

            return spider;
        }
    }


}
