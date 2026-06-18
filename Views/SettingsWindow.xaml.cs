using System.Windows;

namespace PindikOS2
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
        }

        private void Appearance_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Görünüm ayarları açılıyor...", "Ayarlar", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Sound_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Ses ayarları açılıyor...", "Ayarlar", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void System_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Sistem ayarları açılıyor...", "Ayarlar", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("PındıkOS 2.0.0\nWindows 11 Benzeri Masaüstü\n\nGeliştirici: Limon202223", 
                "Hakkında", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}