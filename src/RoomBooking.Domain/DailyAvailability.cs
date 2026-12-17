namespace RoomBooking.Domain
{
    public class DailyAvailability
    {
        public IReadOnlyList<TimeSlot> FreeSlots { get; }
        public decimal Utilization { get; }

        public DailyAvailability(TimeSlot frame, IEnumerable<Booking> bookings)
        {
            Utilization = 0m;
            var freeSlots = new List<TimeSlot>();

            freeSlots.Add(frame);

            FreeSlots = freeSlots;
        }
    }
}
