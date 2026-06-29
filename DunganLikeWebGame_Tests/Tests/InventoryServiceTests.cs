using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;
using DunganLikeWebGame.Services;
using Moq;
using DTOs = DunganLikeWebGame.Objects.DTOs;
using Entities = DunganLikeWebGame.Entities;

namespace DunganLikeWebGame_Tests.Tests
{
    public class InventoryServiceTests
    {
        private static User MockUser() => new()
        {
            Id = 0,
            Rating = 0,
            Currency = 1000
        };

        [Fact]
        public async Task GetAllUserPucks_NotReturnsNull()
        {
            var mockInventoryRepo = new Mock<IInventoryRepository>();
            var mockUser = MockUser();

            var expectedPucks = new List<PuckOwned>();

            mockInventoryRepo.Setup(m => m.GetAllUserPucks(mockUser)).ReturnsAsync(expectedPucks);

            var inventoryService = new InventoryService(mockInventoryRepo.Object);

            var result = await inventoryService.GetAllUserPucks(mockUser);

            Assert.NotNull(result);
            mockInventoryRepo.Verify(repo => repo.GetAllUserPucks(mockUser), Times.Once);
        }


        [Fact]
        public async Task GetAllUserPucks_ReturnsEmptyList_WhenNoPucksFoundOfUser()
        {
            var mockInventoryRepo = new Mock<IInventoryRepository>();
            var mockUser = MockUser();

            var expectedPucks = new List<PuckOwned>();

            mockInventoryRepo.Setup(m => m.GetAllUserPucks(mockUser)).ReturnsAsync(expectedPucks);

            var inventoryService = new InventoryService(mockInventoryRepo.Object);

            var result = await inventoryService.GetAllUserPucks(mockUser);

            Assert.Empty(result);
            mockInventoryRepo.Verify(repo => repo.GetAllUserPucks(mockUser), Times.Once);
        }


        [Fact]
        public async Task GetAllUserPucks_ReturnsPuckOwnedList_WhenPucksFoundOfUser()
        {
            var mockInventoryRepo = new Mock<IInventoryRepository>();
            var mockUser = MockUser();

            var expectedPucks = new List<PuckOwned>()
            {
                new PuckOwned() {
                    Id = 0,
                    OwnerId = mockUser.Id,
                    PuckDefinitionId = 3,
                },
                new PuckOwned() {
                    Id = 1,
                    OwnerId = mockUser.Id,
                    PuckDefinitionId = 2,
                },
                new PuckOwned() {
                    Id = 2,
                    OwnerId = mockUser.Id,
                    PuckDefinitionId = 1,
                },
            };

            mockInventoryRepo.Setup(m => m.GetAllUserPucks(mockUser)).ReturnsAsync(expectedPucks);

            var inventoryService = new InventoryService(mockInventoryRepo.Object);

            var result = await inventoryService.GetAllUserPucks(mockUser);

            Assert.Equal(result, expectedPucks);
            mockInventoryRepo.Verify(repo => repo.GetAllUserPucks(mockUser), Times.Once);
        }                                                                                                       
    }
}
