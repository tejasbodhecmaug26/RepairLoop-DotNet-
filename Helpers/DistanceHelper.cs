namespace RepairLoop.Helpers
{
    public static class DistanceHelper
    {
        public static double CalculateKm(
            double lat1,
            double lon1,
            double lat2,
            double lon2)
        {
            const double earthRadius = 6371;

            double deltaLat = ToRadians(lat2 - lat1);
            double deltaLon = ToRadians(lon2 - lon1);

            double a =
                Math.Pow(Math.Sin(deltaLat / 2), 2) +
                Math.Cos(ToRadians(lat1)) *
                Math.Cos(ToRadians(lat2)) *
                Math.Pow(Math.Sin(deltaLon / 2), 2);

            a = Math.Clamp(a, 0, 1);

            return earthRadius * 2 *
                Math.Asin(Math.Sqrt(a));
        }

        private static double ToRadians(double degrees)
        {
            return degrees * Math.PI / 180;
        }
    }
}