using AbokiFx_bdc.Application.Services;
using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using Moq;

namespace AbokiFx_bdc.Tests.Services
{
    public class LocationServiceTests
    {
        [Fact]
        public async Task GetAllStatesAsync_ReturnsConfiguredStates()
        {
            // Arrange
            var unitOfWorkMock = new Mock<IUnitOfWork>();
            unitOfWorkMock.Setup(u => u.NigeriaLocations.GetAllStatesAsync())
                .ReturnsAsync(new List<NigeriaState>
                {
                    new NigeriaState { Id = 15, Name = "Federal Capital Territory" },
                    new NigeriaState { Id = 25, Name = "Lagos" }
                });

            var service = new LocationService(unitOfWorkMock.Object);

            // Act
            var result = await service.GetAllStatesAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(200, result.Code);
            Assert.NotNull(result.Data);
            Assert.Equal(2, result.Data!.Count);
            Assert.Contains(result.Data, s => s.Name == "Lagos");
        }
    }
}
