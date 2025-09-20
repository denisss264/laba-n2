using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp17
{
    public class Rectangle
    {
        private Point2D topLeft;
        private int width;
        private int height;

        public Rectangle(Point2D topLeft, int width, int height)
        {
            this.topLeft = topLeft;
            this.width = width;
            this.height = height;
        }

        public Point2D getTopLeft() { return topLeft; }
        public int getWidth() { return width; }
        public int getHeight() { return height; }

        public void addX(int x) { topLeft.addX(x); }
        public void addY(int y) { topLeft.addY(y); }

        public Point2D getTopRight() { return new Point2D(topLeft.getX() + width, topLeft.getY()); }
        public Point2D getBottomLeft() { return new Point2D(topLeft.getX(), topLeft.getY() + height); }
        public Point2D getBottomRight() { return new Point2D(topLeft.getX() + width, topLeft.getY() + height); }
    }
}
