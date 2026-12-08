namespace RoomBooking.Domain
{
    public class Booking
    {
        public int RoomId { get; }
        public TimeSlot TimeSlot { get; }
        public BookingStatus Status { get; private set; }
        public int Attendees { get; }
        public Booking(int roomId, TimeSlot timeSlot, int attendees)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(attendees, 1);

            Status = BookingStatus.Confirmed;
            RoomId = roomId;
            TimeSlot = timeSlot;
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
