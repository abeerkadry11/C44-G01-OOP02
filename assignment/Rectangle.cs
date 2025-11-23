using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment
{
    internal struct Rectangle
    {
        #region Attributes
        private double width;
        private double height;

        #endregion


        #region Properties

        public double Width
        {
            get
            {
                return width;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Width cannot be negative.");
                }
                width = value;
            }
        }

        public double Height
        {
            get
            {
                return height;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Height cannot be negative.");
                }
                height = value;
            }
        }

        public double Area
        {
            get
            {
                return Width * Height;
            }
        }

        #endregion


        #region Constructor
        public Rectangle(double width, double height)
        {
            this.Width = width;
            this.Height = height;
        }
        #endregion

        #region Methods

        
        public string DisplayInfo()
        {
            return $"Rectangle: Width = {Width}, Height = {Height}, Area = {Area:f3}";
        }   
        #endregion


    }
}
