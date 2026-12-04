namespace RoomBooking.Domain
{
    public static class BookingRules
    {
        public static bool HasConflict(Booking newBooking, IEnumerable<Booking> existingBookings)
        {
            foreach (var existingBooking in existingBookings)
            {
                var overlaps = newBooking.TimeSlot.Overlaps(existingBooking.TimeSlot);
                if (newBooking.RoomId == existingBooking.RoomId && existingBooking.Status == BookingStatus.Confirmed && overlaps) return true;
            }
            return false;
        }

        public static bool IsWithinCapacity(Booking booking, int capacity)
        {
            return booking.Attendees <= capacity;
        }
        public static bool DateTimeStartsAtOrAfter(Booking booking, DateTime now)
        {
            return booking.TimeSlot.Start >= now;
        }
    }
}
