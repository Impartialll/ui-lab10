using System.Windows;
using System.Windows.Media;

namespace Lab10
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UpdateColor();
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateColor();
        }

        private void UpdateColor()
        {
            if (dockPanel != null && slAlpha != null && slRed != null && slGreen != null && slBlue != null)
            {
                Color color = Color.FromArgb(
                    (byte)slAlpha.Value,
                    (byte)slRed.Value,
                    (byte)slGreen.Value,
                    (byte)slBlue.Value);

                dockPanel.Background = new SolidColorBrush(color);
            }
        }
    }
}