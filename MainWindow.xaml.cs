using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Formats.Asn1.AsnWriter;

namespace WpfApp17
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    Public partial class MainWindow : Window
    {
        Private Random rnd = new Random();
        Private object currentShape;

        Public MainWindow()
        {
            InitializeComponent();

            // Подписываемся на изменения ползунков
            shiftXSlider.ValueChanged += Slider_ValueChanged;
            shiftYSlider.ValueChanged += Slider_ValueChanged;
        }

        Private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            // Обновляем текстовые значения под ползунками
            Var xSlider = sender as Slider;
            If(xSlider != null)
            {
                // Находим TextBlock под ползунком и обновляем значение
                If(xSlider.Name == «shiftXSlider»)
            {
                    Var textBlock = (TextBlock)FindName(«shiftXText»);
                    If(textBlock != null) textBlock.Text = ((int)xSlider.Value).ToString();
                }
                Else if (xSlider.Name == «shiftYSlider»)
            {
                    Var textBlock = (TextBlock)FindName(«shiftYText»);
                    If(textBlock != null) textBlock.Text = ((int)xSlider.Value).ToString();
                }
            }
        }

        Private void DrawLine(Point2D p1, Point2D p2, Brush color)
        {
            Line line = new Line();
            Line.Stroke = color;
            Line.StrokeThickness = 2;
            Line.X1 = p1.getX();
            Line.Y1 = p1.getY();
            Line.X2 = p2.getX();
            Line.Y2 = p2.getY();
            Scene.Children.Add(line);
        }

        Private void ClearScene()
        {
            Scene.Children.Clear();
        }

        Private void CreateTriangle_Click(object sender, RoutedEventArgs e)
        {
            ClearScene();

            Point2D p1 = new Point2D(rnd.Next(50, 300), rnd.Next(50, 300));
            Point2D p2 = new Point2D(rnd.Next(50, 300), rnd.Next(50, 300));
            Point2D p3 = new Point2D(rnd.Next(50, 300), rnd.Next(50, 300));

            currentShape = new Triangle(p1, p2, p3);

            DrawLine(p1, p2, Brushes.Red);
            DrawLine(p2, p3, Brushes.Red);
            DrawLine(p3, p1, Brushes.Red);
        }

        Private void CreateRectangle_Click(object sender, RoutedEventArgs e)
        {
            ClearScene();

            Point2D topLeft = new Point2D(rnd.Next(50, 300), rnd.Next(50, 300));
            Int width = rnd.Next(50, 200);
            Int height = rnd.Next(50, 200);

            currentShape = new Rectangle(topLeft, width, height);
            var rect = (Rectangle)currentShape;

            DrawLine(rect.getTopLeft(), rect.getTopRight(), Brushes.Blue);
            DrawLine(rect.getTopRight(), rect.getBottomRight(), Brushes.Blue);
            DrawLine(rect.getBottomRight(), rect.getBottomLeft(), Brushes.Blue);
            DrawLine(rect.getBottomLeft(), rect.getTopLeft(), Brushes.Blue);
        }

        Private void CreateSquare_Click(object sender, RoutedEventArgs e)
        {
            ClearScene();

            Point2D topLeft = new Point2D(rnd.Next(50, 300), rnd.Next(50, 300));
            Int size = rnd.Next(50, 150);

            currentShape = new Square(topLeft, size);
            var square = (Square)currentShape;

            DrawLine(square.getTopLeft(), square.getTopRight(), Brushes.Green);
            DrawLine(square.getTopRight(), square.getBottomRight(), Brushes.Green);
            DrawLine(square.getBottomRight(), square.getBottomLeft(), Brushes.Green);
            DrawLine(square.getBottomLeft(), square.getTopLeft(), Brushes.Green);
        }

        Private void ApplyShift_Click(object sender, RoutedEventArgs e)
        {
            If(currentShape == null)
            {
                MessageBox.Show(«Сначала создайте фигуру!»);
                Return;
            }

            Int shiftX = (int)shiftXSlider.Value;
            Int shiftY = (int)shiftYSlider.Value;

            ClearScene();

            If(currentShape is Triangle triangle)
            {
                Triangle.addX(shiftX);
                Triangle.addY(shiftY);
                DrawLine(triangle.getP1(), triangle.getP2(), Brushes.Red);
                DrawLine(triangle.getP2(), triangle.getP3(), Brushes.Red);
                DrawLine(triangle.getP3(), triangle.getP1(), Brushes.Red);
            }
            Else if (currentShape is Rectangle rectangle)
            {
                Rectangle.addX(shiftX);
                Rectangle.addY(shiftY);
                DrawLine(rectangle.getTopLeft(), rectangle.getTopRight(), Brushes.Blue);
                DrawLine(rectangle.getTopRight(), rectangle.getBottomRight(), Brushes.Blue);
                DrawLine(rectangle.getBottomRight(), rectangle.getBottomLeft(), Brushes.Blue);
                DrawLine(rectangle.getBottomLeft(), rectangle.getTopLeft(), Brushes.Blue);
            }
            Else if (currentShape is Square square)
            {
                Square.addX(shiftX);
                Square.addY(shiftY);
                DrawLine(square.getTopLeft(), square.getTopRight(), Brushes.Green);
                DrawLine(square.getTopRight(), square.getBottomRight(), Brushes.Green);
                DrawLine(square.getBottomRight(), square.getBottomLeft(), Brushes.Green);
                DrawLine(square.getBottomLeft(), square.getTopLeft(), Brushes.Green);
            }

            // Сбрасываем ползунки после применения сдвига
            shiftXSlider.Value = 0;
            shiftYSlider.Value = 0;
        }
    }


}