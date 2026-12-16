namespace RoomBooking.Domain
{
    public class Booking
    {
        public int RoomId { get; }
        public TimeSlot TimeSlot { get; }
        public BookingStatus Status { get; private set; }
        public int Attendees { get; }
        private const double MinTimeSpan = 15;
        private const double MaxTimeSpan = 480;
        public Booking(int roomId, TimeSlot timeSlot, int attendees)
        {
            ArgumentNullException.ThrowIfNull(timeSlot);
            ArgumentOutOfRangeException.ThrowIfLessThan(attendees, 1);

            if ((timeSlot.End - timeSlot.Start).TotalMinutes < MinTimeSpan || (timeSlot.End - timeSlot.Start).TotalMinutes > MaxTimeSpan)
                throw new ArgumentException($"Time span of: {(timeSlot.End - timeSlot.Start).TotalMinutes} minutes too short or too long. Choose a time span between {MinTimeSpan} - {MaxTimeSpan} minutes");

            Status = BookingStatus.Confirmed;
            TimeSlot = timeSlot;
            RoomId = roomId;
            Attendees = attendees;
        }

        public void Cancel(DateTime now)
        {
            if (Status == BookingStatus.Cancelled)
                throw new InvalidOperationException("Invalid cancellation: Booking has already been cancelled.");

            if (TimeSlot.Start <= now)
                throw new InvalidOperationException($"Invalid cancellation: Cancellation time: {now} must be before booking starts {TimeSlot.Start}.");

            Status = BookingStatus.Cancelled;
        }
    }
}
