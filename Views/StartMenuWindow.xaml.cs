using System.Collections.ObjectModel;
using System.Windows;

namespace PindikOS2
{
    public class ApplicationItem
    {
        public string Name { get; set; } = "";
        public string Icon { get; set; } = "";
        public string Tag { get; set; } = "";
    }

    public partial class StartMenuWindow : Window
    {
        private ObservableCollection<ApplicationItem> pinnedApps;
        private ObservableCollection<ApplicationItem> allApps;

        public StartMenuWindow()
        {
            InitializeComponent();
            pinnedApps = new ObservableCollection<ApplicationItem>();
            allApps = new ObservableCollection<ApplicationItem>();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Pinlenmiş Uygulamalar
            pinnedApps.Add(new ApplicationItem { Name = "Dosya Yöneticisi", Icon = "📂", Tag = "filemanager" });
            pinnedApps.Add(new ApplicationItem { Name = "Not Defteri", Icon = "📝", Tag = "notepad" });
            pinnedApps.Add(new ApplicationItem { Name = "Hesap Makinesi", Icon = "🧮", Tag = "calculator" });
            pinnedApps.Add(new ApplicationItem { Name = "Ayarlar", Icon = "⚙️", Tag = "settings" });

            // Tüm Uygulamalar
            allApps.Add(new ApplicationItem { Name = "Microsoft Edge", Icon = "🌐", Tag = "edge" });
            allApps.Add(new ApplicationItem { Name = "Resim Görüntüleyici", Icon = "🖼️", Tag = "gallery" });
            allApps.Add(new ApplicationItem { Name = "Müzik Çalar", Icon = "🎵", Tag = "music" });
            allApps.Add(new ApplicationItem { Name = "Video Oynatıcı", Icon = "🎬", Tag = "video" });
            allApps.Add(new ApplicationItem { Name = "Hava Durumu", Icon = "⛅", Tag = "weather" });
            allApps.Add(new ApplicationItem { Name = "Harita", Icon = "🗺️", Tag = "maps" });
            allApps.Add(new ApplicationItem { Name = "Takvim", Icon = "📅", Tag = "calendar" });
            allApps.Add(new ApplicationItem { Name = "Saat", Icon = "⏰", Tag = "clock" });

            PinnedAppsPanel.ItemsSource = pinnedApps;
            AllAppsPanel.ItemsSource = allApps;

            // Pencereyi ekranın altında konumlandır
            this.Left = 10;
            this.Top = SystemParameters.PrimaryScreenHeight - 650;
        }

        private void App_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Border border && border.DataContext is ApplicationItem app)
            {
                switch (app.Tag)
                {
                    case "filemanager":
                        OpenFileManager();
                        break;
                    case "notepad":
                        OpenNotepad();
                        break;
                    case "calculator":
                        OpenCalculator();
                        break;
                    case "settings":
                        OpenSettings();
                        break;
                    case "gallery":
                        OpenGallery();
                        break;
                    default:
                        MessageBox.Show($"{app.Name} henüz geliştirilmekte...", "PındıkOS 2", MessageBoxButton.OK, MessageBoxImage.Information);
                        break;
                }
            }
        }

        private void OpenFileManager()
        {
            var window = new FileManagerWindow();
            window.Owner = this.Owner;
            window.Show();
            this.Close();
        }

        private void OpenNotepad()
        {
            var window = new NotepadWindow();
            window.Owner = this.Owner;
            window.Show();
            this.Close();
        }

        private void OpenCalculator()
        {
            var window = new CalculatorWindow();
            window.Owner = this.Owner;
            window.Show();
            this.Close();
        }

        private void OpenSettings()
        {
            var window = new SettingsWindow();
            window.Owner = this.Owner;
            window.Show();
            this.Close();
        }

        private void OpenGallery()
        {
            var window = new GalleryWindow();
            window.Owner = this.Owner;
            window.Show();
            this.Close();
        }

        private void Window_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            // Pencereden ayrıldığında kapat
            // this.Close();
        }
    }
}