using Moq;
using RobotSpider.Domain;
using System;

namespace RobotSpider.Test
{
    public class RobotSpiderTest
    {
        public RobotSpiderTest() {
            var gridMock = new Mock<IGrid>();

        }
        [Fact]
        public void Simulator_CallsCorrectCommands()
        {
            var gridMock = new Mock<IGrid>();
            gridMock.Setup(g => g.IsInside(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            var spider = new Spider(2, 4, new Up());

            var leftMock = new Mock<ICommand>();
            var rightMock = new Mock<ICommand>();
            var forwardMock = new Mock<ICommand>();

            var simulator = new SpiderSimulatorForTest(gridMock.Object,
                ('L', leftMock.Object),
                ('R', rightMock.Object),
                ('F', forwardMock.Object));

            simulator.Run(spider, "LRF");

            leftMock.Verify(c => c.Execute(spider, gridMock.Object), Times.Once);
            rightMock.Verify(c => c.Execute(spider, gridMock.Object), Times.Once);
            forwardMock.Verify(c => c.Execute(spider, gridMock.Object), Times.Once);
        }

        [Fact]
        public void Simulator_IgnoresUnknownCommands()
        {
            var gridMock = new Mock<IGrid>();
            var spider = new Spider(0, 0, new Up());

            var forwardMock = new Mock<ICommand>();

            var simulator = new SpiderSimulatorForTest(gridMock.Object,
                ('F', forwardMock.Object));

            simulator.Run(spider, "FXFZ");

            forwardMock.Verify(c => c.Execute(spider, gridMock.Object), Times.Exactly(2));
        }

    }
}
