namespace RepairLoop.Helpers
{
    public static class AppointmentRules
    {
        public static DateTime NowIndia =>
            DateTimeOffset.UtcNow
                .ToOffset(TimeSpan.FromMinutes(330))
                .DateTime;

        public static bool IsFuture(
            DateOnly date, TimeOnly time)
        {
            return date.ToDateTime(time) > NowIndia;
        }

        public static string? GetValidationError(
            DateOnly date, TimeOnly time)
        {
            var today = DateOnly.FromDateTime(NowIndia);

            if (date < today || date > today.AddDays(30))
            {
                return "Select a date within the next 30 days.";
            }

            if (!IsFuture(date, time))
            {
                return "Appointment must be in the future.";
            }

            if (time < new TimeOnly(9, 0) ||
                time > new TimeOnly(17, 30) ||
                time.Minute % 30 != 0 ||
                time.Ticks % TimeSpan.TicksPerMinute != 0)
            {
                return "Select a 30-minute slot between 9 AM and 5:30 PM.";
            }

            return null;
        }
    }
}