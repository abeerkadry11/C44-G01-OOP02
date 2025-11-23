using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment
{
    internal struct Point
    {
        #region Properties
        public int X { get; set; }
        public int Y { get; set; }

        #endregion

        #region Constructor
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        #endregion

        #region Methods


        public static double Distance(Point left, Point right)
        {
            if (left.X == right.X && left.Y == right.Y)
            {
                return 0;
            }
            double deltaX = right.X - left.X;
            double deltaY = right.Y - left.Y;

            return Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
        }

        #endregion

    }
    
}
