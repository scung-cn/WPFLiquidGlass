using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;


namespace WPFLiquidGlass
{
    class LiquidGlassEffect : ShaderEffect
    { //--- 依赖属性定义 ---

        // 背景输入
        public static readonly DependencyProperty InputProperty = RegisterPixelShaderSamplerProperty("Input", typeof(LiquidGlassEffect), 0);
        // Border 尺寸 (Width, Height)
        public static readonly DependencyProperty BorderSizeProperty = DependencyProperty.Register("BorderSize", typeof(Point), typeof(LiquidGlassEffect), new UIPropertyMetadata(new Point(100, 100), PixelShaderConstantCallback(4)));
        // 圆角半径
        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(double), typeof(LiquidGlassEffect), new UIPropertyMetadata(15.0, PixelShaderConstantCallback(5)));
        // 影响宽度 (像素)
        public static readonly DependencyProperty EffectWidthProperty = DependencyProperty.Register("EffectWidth", typeof(double), typeof(LiquidGlassEffect), new UIPropertyMetadata(10.0, PixelShaderConstantCallback(6)));
        // 折射强度
        public static readonly DependencyProperty RefractionPowerProperty = DependencyProperty.Register("RefractionPower", typeof(double), typeof(LiquidGlassEffect), new UIPropertyMetadata(0.02, PixelShaderConstantCallback(7)));

        public LiquidGlassEffect()
        {
            // 加载编译好的 .ps 资源
            PixelShader = new PixelShader { UriSource = new Uri("pack://application:,,,/WPFLiquidGlass;component/LiquidGlassEffect.ps") };
            UpdateShaderValue(InputProperty);
            UpdateShaderValue(BorderSizeProperty);
            UpdateShaderValue(CornerRadiusProperty);
            UpdateShaderValue(EffectWidthProperty);
            UpdateShaderValue(RefractionPowerProperty);
        }

        //--- 属性暴露 ---
        public Brush Input { get => (Brush)GetValue(InputProperty); set => SetValue(InputProperty, value); }
        public Point BorderSize { get => (Point)GetValue(BorderSizeProperty); set => SetValue(BorderSizeProperty, value); }
        public double CornerRadius { get => (double)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
        public double EffectWidth { get => (double)GetValue(EffectWidthProperty); set => SetValue(EffectWidthProperty, value); }
        public double RefractionPower { get => (double)GetValue(RefractionPowerProperty); set => SetValue(RefractionPowerProperty, value); }
    }
}
