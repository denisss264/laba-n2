using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp17
{
    public class Square
    {
        private Point2D topLeft;
        private int size;

        public Square(Point2D topLeft, int size)
        {
            this.topLeft = topLeft;
            this.size = size;
        }

        public Point2D getTopLeft() { return topLeft; }
        public int getSize() { return size; }

        public void addX(int x) { topLeft.addX(x); }
        public void addY(int y) { topLeft.addY(y); }


        public Point2D getTopRight() { return new Point2D(topLeft.getX() + size, topLeft.getY()); }
        public Point2D getBottomLeft() { return new Point2D(topLeft.getX(), topLeft.getY() + size); }
        public Point2D getBottomRight() { return new Point2D(topLeft.getX() + size, topLeft.getY() + size); }
    }
}
