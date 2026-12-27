using System.Drawing;

namespace Heroes.Battle.BattleMap.Utils
{
    internal static class DistanceExtensions
    {
        public static IEnumerable<Point> GetPointsInRadius(this Point center, int radius, bool includeCenter = false)
        {
            var result = new List<Point>();
            int radiusSquared = radius * radius;

            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    if (!includeCenter && dx == 0 && dy == 0)
                        continue;

                    if (dx * dx + dy * dy <= radiusSquared)
                    {
                        result.Add(new Point(center.X + dx, center.Y + dy));
                    }
                }
            }

            return result;
        }
    }
}
