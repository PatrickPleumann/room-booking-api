using RoomBooking.Domain;

namespace RoomBooking.Tests
{
    public class BookingTests
    {
        private int RoomId = 1;
        DateOnly testDate = new DateOnly(2026, 6, 1);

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

        [Fact]
        public void Cancel_CancellationRightBeforeBookingStarts_BookingStatusGetsCancelled() //Happy Path
        {
            //arrange
            var attendees = 10;
            var timeSlot = ReturnNewTimeSlot(10,0,11,0);
            var booking = new Booking(RoomId, timeSlot, attendees);
            var validCancellationDateTime = new DateTime(testDate, new TimeOnly(9, 59));
            //act

            booking.Cancel(validCancellationDateTime);

            //assert
            Assert.Equal(BookingStatus.Cancelled, booking.Status);
        }

        [Theory]
        [InlineData(10, 0)]
        [InlineData(10,30)]
        public void Cancel_CancellationAttemptAtVariousInvalidTimes_ThrowsInvalidOperationException(int nowTimeHrs, int nowTimeMinutes)
        {
            //arrange
            var attendees = 10;
            var timeSlot = ReturnNewTimeSlot(10,0,11,0);
            var booking = new Booking(RoomId, timeSlot, attendees);
            var invalidCancellationDateTime = new DateTime(testDate,new TimeOnly(nowTimeHrs, nowTimeMinutes));

            //act & assert
            Assert.Throws<InvalidOperationException>(() => booking.Cancel(invalidCancellationDateTime));
        }

        [Fact]
        public void Cancel_BookingGetsCancelledTwice_ThrowsInvalidOperationException()
        {
            //arrange
            var attendees = 10;
            var timeSlot = ReturnNewTimeSlot(10, 0, 11, 0);
            var booking = new Booking(RoomId, timeSlot, attendees);
            var firstcancellationTime = new DateTime(testDate, new TimeOnly(9, 0));

            booking.Cancel(firstcancellationTime);

            var secondCancellationTime = new DateTime(testDate, new TimeOnly(9, 30));

            //act && assert
            Assert.Throws<InvalidOperationException>(() => booking.Cancel(secondCancellationTime));
        }




        /// <summary>
        /// Returns TimeSlot with fixed times from 10:00 to 12:00.
        /// </summary>
        /// <returns></returns>
        private TimeSlot ReturnNewTimeSlot() 
        {
            var startTime = new TimeOnly(10, 0);
            var startDateTime = new DateTime(testDate, startTime);

            var endTime = new TimeOnly(12, 0);
            var endDateTime = new DateTime(testDate, endTime);

            var timeSlot = new TimeSlot(startDateTime, endDateTime);

            return timeSlot;
        }

        /// <summary>
        /// Returns TimeSlot with variable times, passed as arguments: 
        /// </summary>
        /// <param name="startHrs"></param>
        /// <param name="startMinutes"></param>
        /// <param name="endHrs"></param>
        /// <param name="endMinutes"></param>
        /// <returns></returns>
        private TimeSlot ReturnNewTimeSlot(int startHrs, int startMinutes, int endHrs, int endMinutes)
        {
            var startTime = new TimeOnly(startHrs, startMinutes);
            var startDateTime = new DateTime(testDate, startTime);

            var endTime = new TimeOnly(endHrs, endMinutes);
            var endDateTime = new DateTime(testDate, endTime);

            var timeSlot = new TimeSlot(startDateTime, endDateTime);

            return timeSlot;
        }
    }
}
