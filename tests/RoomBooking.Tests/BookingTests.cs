using RoomBooking.Domain;

namespace RoomBooking.Tests
{
    public class BookingTests
    {
        private int RoomId = 1;

        [Fact]
        public void Ctor_AttendeesIsZero_ThrowArgumentOutOfRangeException()
        {
            //arrange
            var attendees = 0;
            var timeSlot = ReturnNewTimeSlot();

            //act && 
            Assert.Throws<ArgumentOutOfRangeException>(() => new Booking(RoomId, timeSlot, attendees));
        }

        [Fact]
        public void Ctor_AttendeesIsNegativeOne_ThrowArgumentOutOfRangeException()
        {
            //arrange
            var attendees = -1;
            var timeSlot = ReturnNewTimeSlot();

            //act && assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new Booking(RoomId, timeSlot, attendees));
        }

        [Fact]
        public void Ctor_AttendeesIsOne_AssignValues()
        {
            //arrange
            var attendees = 1;
            var timeSlot = ReturnNewTimeSlot();

            //act
            var booking = new Booking(RoomId, timeSlot, attendees);

            //assert
            Assert.Equal(RoomId, booking.RoomId);
            Assert.Equal(1, booking.Attendees);
            Assert.Equal(timeSlot, booking.TimeSlot);
        }

        private TimeSlot ReturnNewTimeSlot()
        {
            var dateOnly = new DateOnly(2026, 11, 25);

            var startTime = new TimeOnly(10, 0);
            var startDateTime = new DateTime(dateOnly, startTime);

            var endTime = new TimeOnly(12, 0);
            var endDateTime = new DateTime(dateOnly, endTime);

            var timeSlot = new TimeSlot(startDateTime, endDateTime);

            return timeSlot;
        }
    }
}
