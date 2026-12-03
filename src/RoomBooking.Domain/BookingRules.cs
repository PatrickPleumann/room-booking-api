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
    }
}
