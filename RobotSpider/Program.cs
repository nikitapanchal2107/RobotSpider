using RobotSpider.Application;
using RobotSpider.Infrastructure;

namespace RobotSpider
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var lines = ReadAllInputLines();

            var parser = new InputParser();
            var (grid, spider, commands) = parser.Parse(lines);

            var simulator = new SpiderSimulator(grid);
            var formatter = new OutputFormatter();

            var finalSpider = simulator.Run(spider, commands);

            Console.WriteLine(formatter.Format(finalSpider));


        }

        private static IEnumerable<string> ReadAllInputLines()
        {
            string? line;
            while (!string.IsNullOrWhiteSpace(line = Console.ReadLine()))
                yield return line;
        }


    }
}
