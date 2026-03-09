using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace WPFLiquidGlass
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Point _clickPosition;
        private bool _isDragging = false;
        public MainWindow()
        {
            InitializeComponent();
        }

        public void GlassCard_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                DragMove();
            }
        }

        private void GlassBorder_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                Console.WriteLine("GlassBorder_MouseDown");
                _isDragging = true;
                _clickPosition = e.GetPosition(this); // 记录点击相对位置
                MainBorder.CaptureMouse();

                // 绑定鼠标移动和松开事件
                this.MouseMove += Window_MouseMove;
                this.MouseUp += Window_MouseUp;
            }
        }

        private void Window_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                Point mousePos = e.GetPosition(this);

                // 计算新的 Margin (防止由于 HorizontalAlignment 导致的坐标偏移)
                double newLeft = mousePos.X - _clickPosition.X;
                double newTop = mousePos.Y - _clickPosition.Y;

                Console.WriteLine($"MouseMove: {mousePos}, New Margin: {newLeft}, {newTop}");

                MainBorder.Margin = new Thickness(newLeft, newTop, 0, 0);
                //MainBorder.X = newLeft;
                //MainBorder.Y = newTop;

                UpdateGlassEffect();
            }
        }

        private void Window_MouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            _clickPosition = e.GetPosition(this);
            MainBorder.MouseMove -= Window_MouseMove;
            this.MouseUp -= Window_MouseUp;
        }

        // 关键方法：更新玻璃内部透视的图像位置
        private void UpdateGlassEffect()
        {
            // 1. 同步物理尺寸
            MyEffect.BorderSize = new Point(MainBorder.ActualWidth, MainBorder.ActualHeight);

            // 2. 同步圆角
            MyEffect.CornerRadius = MainBorder.CornerRadius.TopLeft;

            // 计算 Border 相对于背景图的坐标
            var transform = MainBorder.TransformToVisual(BgImage);
            Point offset = transform.Transform(new Point(0, 0));

            // 创建一个只采样 Border 下方区域的 VisualBrush
            VisualBrush vb = new VisualBrush(BgImage)
            {
                Viewbox = new Rect(offset.X, offset.Y, MainBorder.ActualWidth, MainBorder.ActualHeight),
                ViewboxUnits = BrushMappingMode.Absolute,
                Stretch = Stretch.None
            };

            // 如果你有自定义 Shader，把 vb 赋值给 Shader 的 Input
            // 这里简单演示直接赋值给背景
            //GlassBorder.Background = vb;

            MyEffect.Input = vb;

        }

        private void MainBorder_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateGlassEffect();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            UpdateGlassEffect();
        }
    }
}
