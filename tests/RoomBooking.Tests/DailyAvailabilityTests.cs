using RoomBooking.Domain;

namespace RoomBooking.Tests
{
    public class DailyAvailabilityTests
    {
        DateOnly testDate = new DateOnly(2026, 6, 1);

        [Fact]
        public void Ctor_NoBookings_ReturnsFullAvailability()
        {
            //arrange
            var startTimeOnly = new TimeOnly(8, 0);
            var endTimeOnly = new TimeOnly(18, 0);

            var frameStart = new DateTime(testDate, startTimeOnly);
            var frameEnd = new DateTime(testDate, endTimeOnly);

            var frame = new TimeSlot(frameStart, frameEnd);
            List<Booking> noBookings = new();

            //act
            var availability = new DailyAvailability(frame, noBookings);

            //assert
            Assert.Equal(0m, availability.Utilization);
            var freeSlot = Assert.Single(availability.FreeSlots);
            Assert.Equal(frameStart, freeSlot.Start);
            Assert.Equal(frameEnd, freeSlot.End);
        }
    }
}
