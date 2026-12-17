using RoomBooking.Domain;

namespace RoomBooking.Tests
{
    public class BookingRulesTests
    {
        DateOnly testDate = new DateOnly(2026, 6, 1);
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
                new DateTime(testDate, new TimeOnly(existingStartTimeHrs, existingStartTimeMinutes)),
                new DateTime(testDate, new TimeOnly(existingEndTimeHrs, existingEndTimeMinutes))),1);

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
                new DateTime(testDate, new TimeOnly(11, 0)),
                new DateTime(testDate, new TimeOnly(13, 0))),1);

            var validCancellationTime = new DateTime(testDate, new TimeOnly(10, 0));
            existingBooking.Cancel(validCancellationTime);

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
                new DateTime(testDate, new TimeOnly(13, 0)),
                new DateTime(testDate, new TimeOnly(14, 0))),1);

            var bookingWithConflict = new Booking(1, new TimeSlot( //existing
                new DateTime(testDate, new TimeOnly(11, 0)),
                new DateTime(testDate, new TimeOnly(13, 0))),1);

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

        [Theory]
        [InlineData(11, 59, false)]
        [InlineData(12, 0, true)]
        [InlineData(12, 1, true)]
        public void DateTimeStartsAtOrAfter_ValidateDateTime_ReturnsTrueOrFalse(int startingHours, int startingMinutes, bool expectedResult)
        {
            //arrange
            int roomId = 1;
            int attendees = 5;

            var timeOnly = new TimeOnly(startingHours, startingMinutes);
            var dateTimeStart = new DateTime(testDate, timeOnly);
            var dateTimeEnd = new DateTime(testDate, timeOnly.AddHours(1));

            var timeSlot = new TimeSlot(dateTimeStart, dateTimeEnd);
            var booking = new Booking(roomId, timeSlot, attendees);

            var dateTimeNow = new DateTime(testDate, new TimeOnly(12, 0));

            //act
            var result = BookingRules.DateTimeStartsAtOrAfter(booking, dateTimeNow);

            //assert
            Assert.Equal(expectedResult, result);
        }


        /// <summary>
        /// Helper Method: Returns a new "Booking"-Object for testing reasons.
        /// </summary>
        /// <returns></returns>

        private Booking ReturnNewBooking()
        {
            int roomId = 1;
            int attendees = 1;

            var startTime = new TimeOnly(10, 0);
            var startDateTime = new DateTime(testDate, startTime);

            var endTime = new TimeOnly(12, 0);
            var endDateTime = new DateTime(testDate, endTime);

            var timeSlot = new TimeSlot(startDateTime, endDateTime);

            var newBooking = new Booking(roomId, timeSlot,attendees);

            return newBooking;
        }

        /// <summary>
        /// Helper Method: Returns a new "Booking"-Object, with variable attendees as parameter
        /// </summary>
        /// <param name="attendees">Builds object with THIS amount of attendees value.</param>
        /// <returns></returns>
        private Booking ReturnNewBookingWithAttendees(int attendees)
        {
            int roomId = 1;

            var startTime = new TimeOnly(10, 0);
            var startDateTime = new DateTime(testDate, startTime);

            var endTime = new TimeOnly(12, 0);
            var endDateTime = new DateTime(testDate, endTime);

            var timeSlot = new TimeSlot(startDateTime, endDateTime);

            var newBooking = new Booking(roomId, timeSlot, attendees);

            return newBooking;
        }
    }
}
