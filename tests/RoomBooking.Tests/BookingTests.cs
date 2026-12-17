using RoomBooking.Domain;

namespace RoomBooking.Tests
{
    public class BookingTests
    {
        private const int Attendees = 10;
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
            var timeSlot = ReturnNewTimeSlot(10,0,11,0);
            var booking = new Booking(RoomId, timeSlot, Attendees);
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
            var timeSlot = ReturnNewTimeSlot(10,0,11,0);
            var booking = new Booking(RoomId, timeSlot, Attendees);
            var invalidCancellationDateTime = new DateTime(testDate,new TimeOnly(nowTimeHrs, nowTimeMinutes));

            //act & assert
            Assert.Throws<InvalidOperationException>(() => booking.Cancel(invalidCancellationDateTime));
        }

        [Fact]
        public void Cancel_BookingGetsCancelledTwice_ThrowsInvalidOperationException()
        {
            //arrange
            var timeSlot = ReturnNewTimeSlot(10, 0, 11, 0);
            var booking = new Booking(RoomId, timeSlot, Attendees);
            var firstcancellationTime = new DateTime(testDate, new TimeOnly(9, 0));

            booking.Cancel(firstcancellationTime);

            var secondCancellationTime = new DateTime(testDate, new TimeOnly(9, 30));

            //act && assert
            Assert.Throws<InvalidOperationException>(() => booking.Cancel(secondCancellationTime));
        }

        [Theory]
        [InlineData(14)]
        [InlineData(481)]

        public void Ctor_DurationTooShortOrTooLong_ThrowsArgumentException(int duration)
        {
            //arrange
            var dateTimeStart = new DateTime(testDate, new TimeOnly(8, 0));
            var dateTimeEnd = dateTimeStart.AddMinutes(duration);
            var timeSlot = new TimeSlot(dateTimeStart, dateTimeEnd);

            //act && assert
            Assert.Throws<ArgumentException>(() => new Booking(RoomId, timeSlot, Attendees));
        }

        [Theory]
        [InlineData(15)]
        [InlineData(480)]

        public void Ctor_ValidDuration_AssignsValues(int duration) //Happy Path
        {
            //arrange
            var dateTimeStart = new DateTime(testDate, new TimeOnly(8, 0));
            var dateTimeEnd = dateTimeStart.AddMinutes(duration);
            var timeSlot = new TimeSlot(dateTimeStart, dateTimeEnd);

            //act
            var booking = new Booking(RoomId, timeSlot, Attendees);

            //assert
            Assert.Equal(dateTimeStart, booking.TimeSlot.Start);
            Assert.Equal(dateTimeEnd, booking.TimeSlot.End);
        }

        [Fact]
        public void Ctor_TimeSlotIsNull_ThrowsArgumentNullException()
        {
            //arrange
            TimeSlot? timeSlot = null;

            //act && assert
            Assert.Throws<ArgumentNullException>(() => new Booking(RoomId, timeSlot, Attendees));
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
