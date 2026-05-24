// File: EventControllerTests.cs (in CampusBuzzAPI.Tests project)
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusBuzzAPI.Controllers;
using CampusBuzzAPI.Data;
using CampusBuzzAPI.Models;
using Xunit;

namespace CampusBuzzAPI.Tests
{
    public class EventControllerTests
    {
        private AppDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var context = new AppDbContext(options);
            context.Events.AddRange(
                new Event { Id = 1, EventTitle = "Tech Workshop", Location = "Lab A", TicketPrice = 50 },
                new Event { Id = 2, EventTitle = "Music Festival", Location = "Main Hall", TicketPrice = 120 }
            );
            context.SaveChanges();
            return context;
        }
        [Fact]
        public async Task GetAllEvents_ReturnsOk_WithNonNullList()
        {
            var context = GetInMemoryDbContext();
            var controller = new EventController(context);
            var result = await controller.GetAllEvents();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);
            var events = Assert.IsType<List<Event>>(okResult.Value);
            Assert.Equal(2, events.Count);
        }
        [Fact]
        public async Task GetEventById_ReturnsOk_WithNonNullEvent()
        {
            var context = GetInMemoryDbContext();
            var controller = new EventController(context);
            var result = await controller.GetEventById(1);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.NotNull(okResult.Value);
            var ev = Assert.IsType<Event>(okResult.Value);
            Assert.Equal("Tech Workshop", ev.EventTitle);
        }
    }
}
