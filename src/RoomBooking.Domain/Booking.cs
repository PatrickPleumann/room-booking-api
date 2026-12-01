namespace RoomBooking.Domain
{
    public class Booking
    {
        public int RoomId { get;}
        public TimeSlot TimeSlot { get;}
        public BookingStatus Status { get; private set; }
        public Booking(int roomId, TimeSlot timeSlot)
        {
            Status = BookingStatus.Confirmed;
            RoomId = roomId;
            TimeSlot = timeSlot;
        }

        public void Cancel() => Status = BookingStatus.Cancelled;
    }
}
