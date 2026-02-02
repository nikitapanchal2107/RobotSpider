using RobotSpider.Domain;
using System;

namespace RobotSpider.Infrastructure
{
    public class InputParser
    {
        public (IGrid grid, Spider spider, string commands) Parse(IEnumerable<string> lines)
        {
            var enumerator = lines.GetEnumerator();

            // Grid
            enumerator.MoveNext();
            var gridParts = enumerator.Current.Split(' ');
            var maxX = int.Parse(gridParts[0]);
            var maxY = int.Parse(gridParts[1]);
            var grid = new WallGrid(maxX, maxY);

            // Spider position
            enumerator.MoveNext();
            var posParts = enumerator.Current.Split(' ');
            var x = int.Parse(posParts[0]);
            var y = int.Parse(posParts[1]);
            var orientationWord = posParts[2];

            IOrientation orientation = orientationWord switch
            {
                "Up" => new Up(),
                "Down" => new Down(),
                "Left" => new Left(),
                "Right" => new Right(),
                _ => throw new InvalidOperationException("Invalid orientation")
            };

            var spider = new Spider(x, y, orientation);

            // Commands
            enumerator.MoveNext();
            var commands = enumerator.Current.Trim();

            return (grid, spider, commands);
        }



    }
}
