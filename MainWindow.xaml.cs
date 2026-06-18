using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace PindikOS2
{
    public partial class MainWindow : Window
    {
        private bool isStartMenuOpen = false;
        private Window? startMenuWindow;
        private DispatcherTimer? clockTimer;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Saat güncelleme timer
            clockTimer = new DispatcherTimer();
            clockTimer.Interval = TimeSpan.FromSeconds(1);
            clockTimer.Tick += (s, args) =>
            {
                ClockText.Text = DateTime.Now.ToString("HH:mm");
            };
            clockTimer.Start();
            ClockText.Text = DateTime.Now.ToString("HH:mm");

            // Pencereyi ekrana göre ayarla
            this.Left = 0;
            this.Top = 0;
            this.Width = SystemParameters.PrimaryScreenWidth;
            this.Height = SystemParameters.PrimaryScreenHeight;
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (isStartMenuOpen)
            {
                startMenuWindow?.Close();
                isStartMenuOpen = false;
            }
            else
            {
                startMenuWindow = new StartMenuWindow();
                startMenuWindow.Owner = this;
                startMenuWindow.Show();
                isStartMenuOpen = true;

                startMenuWindow.Closed += (s, args) =>
                {
                    isStartMenuOpen = false;
                    startMenuWindow = null;
                };
            }
        }

        private void OpenFileManager_Click(object sender, RoutedEventArgs e)
        {
            var fileManagerWindow = new FileManagerWindow();
            fileManagerWindow.Owner = this;
            fileManagerWindow.Show();
            AddToTaskbar("📂 Dosya Yöneticisi");
        }

        private void OpenNotepad_Click(object sender, RoutedEventArgs e)
        {
            var notepadWindow = new NotepadWindow();
            notepadWindow.Owner = this;
            notepadWindow.Show();
            AddToTaskbar("📝 Not Defteri");
        }

        private void OpenCalculator_Click(object sender, RoutedEventArgs e)
        {
            var calcWindow = new CalculatorWindow();
            calcWindow.Owner = this;
            calcWindow.Show();
            AddToTaskbar("🧮 Hesap Makinesi");
        }

        private void AddToTaskbar(string appName)
        {
            var button = new Button
            {
                Content = appName,
                Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(62, 62, 62)),
                Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 255, 255)),
                Padding = new Thickness(10, 5, 10, 5),
                Margin = new Thickness(5, 0, 5, 0),
                BorderThickness = new Thickness(0),
                FontSize = 11,
                VerticalAlignment = VerticalAlignment.Center
            };

            TaskbarAppsPanel.Children.Add(button);
        }
    }
}