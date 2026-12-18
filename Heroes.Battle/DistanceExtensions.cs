using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Heroes.Battle
{
    internal static class DistanceExtensions
    {
        public static IEnumerable<Point> GetPointsInSquare(this Point center, int radius, bool includeCenter = false)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    if (!includeCenter && dx == 0 && dy == 0) continue;

                    yield return new Point(center.X + dx, center.Y + dy);
                }
            }
        }
    }
}
