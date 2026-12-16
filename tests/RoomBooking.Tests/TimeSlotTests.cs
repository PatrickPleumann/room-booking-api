using RoomBooking.Domain;

namespace RoomBooking.Tests
{
   
    public class TimeSlotTests
    {
        DateOnly testDate = new DateOnly(2026, 6, 1);


        [Fact]
        public void Ctor_EndBeforeStart_ThrowsArgumentException()
        {
            //arrange
            var endTime = new TimeOnly(10, 0);
            var endDateTime = new DateTime(testDate, endTime);

            var startTime = new TimeOnly(14, 15);
            var startDateTime = new DateTime(testDate, startTime);


            //act & assert
            Assert.Throws<ArgumentException>(() => new TimeSlot(startDateTime, endDateTime));
        }

        [Fact]
        public void Ctor_EndEqualsStart_ThrowsArgumentException()
        {
            //arrange
            var time = new TimeOnly(10, 0);

            var dateTime = new DateTime(testDate, time);

            //act & assert
            Assert.Throws<ArgumentException>(() => new TimeSlot(dateTime, dateTime));
        }

        [Theory]  //hrs  min  hrs  min
        [InlineData(10  ,0,   14,  15)]
        [InlineData(10  ,0,   10,  1)]
        [InlineData(8,   0,   18,  0)]
        public void Ctor_ValidInput_AssignsValues(int startHrs, int startMinutes, int endHrs, int endMinutes)
        {
            //arrange
            var startTime = new TimeOnly(startHrs, startMinutes);
            var startDateTime = new DateTime(testDate, startTime);

            var endTime = new TimeOnly(endHrs, endMinutes);
            var endDateTime = new DateTime(testDate, endTime);

            //act 
            var timeSlot = new TimeSlot(startDateTime, endDateTime);

            //assert
            Assert.Equal(startDateTime, timeSlot.Start);
            Assert.Equal(endDateTime, timeSlot.End);
        }


        [Theory] // hrs  min  hrs  min
        [InlineData(9,   0,   11,  0,  true)]
        [InlineData(11,  0,   13,  0,  true)]
        [InlineData(10,  30,  11,  30, true)]
        [InlineData(9,   0,   13,  0,  true)]
        [InlineData(9,   0,   10,  0,  false)]
        [InlineData(12,  0,   13,  0,  false)]
        [InlineData(8,   0,   9,   0,  false)]
        [InlineData(13,  0,   14,  0,  false)]
        public void Overlaps_OtherSlotInVariousPositions_ReturnsTrueOnlyOnOverlap(int otherStartHour, int otherStartMinute, int otherEndHour, int otherEndMinute, bool isColliding)
        {
            //arrange
            var dateTimeStart = new DateTime(testDate, new TimeOnly(10, 0));
            var dateTimeEnd = new DateTime(testDate, new TimeOnly(12, 0));

            var timeSlot = new TimeSlot(dateTimeStart, dateTimeEnd);

            var otherTimeSlot = new TimeSlot(
                new DateTime(testDate, new TimeOnly(otherStartHour, otherStartMinute)),
                new DateTime(testDate, new TimeOnly(otherEndHour, otherEndMinute)));

            //act
            var collision = timeSlot.Overlaps(otherTimeSlot);

            //assert
            Assert.Equal(isColliding, collision);
        }
    }
}
