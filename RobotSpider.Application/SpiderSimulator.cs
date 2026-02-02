using RobotSpider.Domain;
using System;
using System.Collections.Generic;
using System.Text;

using RobotSpider.Domain;
namespace RobotSpider.Application
{
    public class SpiderSimulator : ISpidertSimulator
    {
        protected readonly IGrid Grid;
        protected readonly Dictionary<char, ICommand> Commands;

        public SpiderSimulator(IGrid grid)
        {
            Grid = grid;
            Commands = new()
        {
            { 'L', new TurnLeftCommand() },
            { 'R', new TurnRightCommand() },
            { 'F', new MoveForwardCommand() }
        };
        }

        public virtual Spider Run(Spider spider, string instructions)
        {
            foreach (var c in instructions)
            {
                if (Commands.TryGetValue(c, out var command))
                    command.Execute(spider, Grid);
            }

            return spider;
        }



    }
}
