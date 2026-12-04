using RoomBooking.Domain;

namespace RoomBooking.Tests
{
    public class BookingRulesTests
    {
        DateOnly dateOnly = new DateOnly(2026, 11, 25);
        private const int RoomCapacity = 10;

        [Fact]
        public void HasConflict_NoExistingBookings_ReturnsFalse()
        {
            //arrange
            var newBooking = ReturnNewBooking();

            //act
            var result = BookingRules.HasConflict(newBooking, new List<Booking>());

            //assert
            Assert.False(result);
        }

        [Theory]//  id | startTime |  endTime |  bool
        [InlineData(1,    11,   0,     13, 0,    true)]
        [InlineData(1,    13,   0,     14, 0,    false)]
        [InlineData(2,    11,   0,     13, 0,    false)]

        public void HasConflict_OneConfirmedExistingBooking_ReturnsExpectedResult(
            int existingRoomId, int existingStartTimeHrs, int existingStartTimeMinutes, int existingEndTimeHrs, int existingEndTimeMinutes, bool newBookingConflictsWithExisting)
        {
            //arrange
            var newBooking = ReturnNewBooking();

            var existingBooking = new Booking(existingRoomId, new TimeSlot(  //existing
                new DateTime(dateOnly, new TimeOnly(existingStartTimeHrs, existingStartTimeMinutes)),
                new DateTime(dateOnly, new TimeOnly(existingEndTimeHrs, existingEndTimeMinutes))),1);

            var bookingsList = new List<Booking>();
            bookingsList.Add(existingBooking);

            //act
            var result = BookingRules.HasConflict(newBooking, bookingsList);

            //assert
            Assert.Equal(newBookingConflictsWithExisting, result);
        }


        [Fact]
        public void HasConflict_ExistingBookingIsCancelled_ReturnsFalse()
        {
            //arrange
            var newBooking = ReturnNewBooking();

            var existingBooking = new Booking(1, new TimeSlot( //existing
                new DateTime(dateOnly, new TimeOnly(11, 0)),
                new DateTime(dateOnly, new TimeOnly(13, 0))),1);

            existingBooking.Cancel();

            var bookingsList = new List<Booking>();
            bookingsList.Add(existingBooking);

            //act
            var result = BookingRules.HasConflict(newBooking, bookingsList);

            //assert
            Assert.False(result);
        }

        [Fact]
        public void HasConflict_MultipleBookingsExistOneIsOverlapping_ReturnsTrue()
        {
            //arrange
            var newBooking = ReturnNewBooking();

            var bookingWithoutConflict = new Booking(1, new TimeSlot( //existing
                new DateTime(dateOnly, new TimeOnly(13, 0)),
                new DateTime(dateOnly, new TimeOnly(14, 0))),1);

            var bookingWithConflict = new Booking(1, new TimeSlot( //existing
                new DateTime(dateOnly, new TimeOnly(11, 0)),
                new DateTime(dateOnly, new TimeOnly(13, 0))),1);

            var bookingsList = new List<Booking>();
            bookingsList.Add(bookingWithoutConflict);
            bookingsList.Add(bookingWithConflict);

            //act
            var result = BookingRules.HasConflict(newBooking, bookingsList);

            //assert
            Assert.True(result);
        }

        [Fact]
        public void IsWithinCapacity_AttendeesExceedCapacity_ReturnsFalse()
        {
            //arrange
            int attendees = RoomCapacity + 1;
            var booking = ReturnNewBookingWithAttendees(attendees);

            //act
            var result = BookingRules.IsWithinCapacity(booking, RoomCapacity);

            //assert
            Assert.False(result);
        }

        [Fact]
        public void IsWithinCapacity_AttendeesIsEqualCapacity_ReturnsTrue()
        {
            //arrange
            int attendees = RoomCapacity;
            var booking = ReturnNewBookingWithAttendees(attendees);

            //act
            var result = BookingRules.IsWithinCapacity(booking, RoomCapacity);

            //assert
            Assert.True(result);
        }

        [Fact]
        public void IsWithinCapacity_AttendeesBelowCapacity_ReturnsTrue()
        {
            //arrange
            int attendees = RoomCapacity - 1;
            var booking = ReturnNewBookingWithAttendees(attendees);

            //act
            var result = BookingRules.IsWithinCapacity(booking, RoomCapacity);

            //assert
            Assert.True(result);
        }


        private Booking ReturnNewBooking()
        {
            int roomId = 1;
            int attendees = 1;

            var startTime = new TimeOnly(10, 0);
            var startDateTime = new DateTime(dateOnly, startTime);

            var endTime = new TimeOnly(12, 0);
            var endDateTime = new DateTime(dateOnly, endTime);

            var timeSlot = new TimeSlot(startDateTime, endDateTime);

            var newBooking = new Booking(roomId, timeSlot,attendees);

            return newBooking;
        }

        private Booking ReturnNewBookingWithAttendees(int attendees)
        {
            int roomId = 1;

            var startTime = new TimeOnly(10, 0);
            var startDateTime = new DateTime(dateOnly, startTime);

            var endTime = new TimeOnly(12, 0);
            var endDateTime = new DateTime(dateOnly, endTime);

            var timeSlot = new TimeSlot(startDateTime, endDateTime);

            var newBooking = new Booking(roomId, timeSlot, attendees);

            return newBooking;
        }
    }
}
