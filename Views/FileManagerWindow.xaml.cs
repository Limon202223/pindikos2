using System;
using System.Collections.ObjectCollection;
using System.IO;
using System.Linq;
using System.Windows;

namespace PindikOS2
{
    public class FileItem
    {
        public string Type { get; set; } = "";
        public string Name { get; set; } = "";
        public string Size { get; set; } = "";
        public string Modified { get; set; } = "";
        public string Path { get; set; } = "";
    }

    public partial class FileManagerWindow : Window
    {
        private string currentPath = "";
        private Stack<string> navigationHistory = new Stack<string>();

        public FileManagerWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            currentPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            LoadDirectory(currentPath);
        }

        private void LoadDirectory(string path)
        {
            try
            {
                var files = new System.Collections.ObjectModel.ObservableCollection<FileItem>();
                var dirInfo = new DirectoryInfo(path);

                // Klasörleri listele
                foreach (var dir in dirInfo.GetDirectories())
                {
                    files.Add(new FileItem
                    {
                        Type = "📁 Klasör",
                        Name = dir.Name,
                        Size = "-",
                        Modified = dir.LastWriteTime.ToString("dd.MM.yyyy HH:mm"),
                        Path = dir.FullName
                    });
                }

                // Dosyaları listele
                foreach (var file in dirInfo.GetFiles())
                {
                    var size = file.Length > 1024 * 1024 ? 
                        $"{file.Length / (1024 * 1024)} MB" : 
                        $"{file.Length / 1024} KB";

                    var icon = GetFileIcon(file.Extension);

                    files.Add(new FileItem
                    {
                        Type = icon,
                        Name = file.Name,
                        Size = size,
                        Modified = file.LastWriteTime.ToString("dd.MM.yyyy HH:mm"),
                        Path = file.FullName
                    });
                }

                FilesDataGrid.ItemsSource = files;
                PathTextBlock.Text = path;
                currentPath = path;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Dosya Yöneticisi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetFileIcon(string extension)
        {
            return extension.ToLower() switch
            {
                ".txt" => "📄 Metin",
                ".pdf" => "📕 PDF",
                ".jpg" or ".jpeg" or ".png" or ".bmp" => "🖼️ Resim",
                ".mp3" or ".wav" or ".flac" => "🎵 Müzik",
                ".mp4" or ".avi" or ".mkv" => "🎬 Video",
                ".zip" or ".rar" or ".7z" => "📦 Sıkıştırılmış",
                ".exe" => "⚙️ Uygulama",
                _ => "📎 Dosya"
            };
        }

        private void FilesDataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (FilesDataGrid.SelectedItem is FileItem item)
            {
                if (item.Type.Contains("Klasör"))
                {
                    navigationHistory.Push(currentPath);
                    LoadDirectory(item.Path);
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (navigationHistory.Count > 0)
            {
                LoadDirectory(navigationHistory.Pop());
            }
        }

        private void UpButton_Click(object sender, RoutedEventArgs e)
        {
            var parentDir = Directory.GetParent(currentPath);
            if (parentDir != null)
            {
                LoadDirectory(parentDir.FullName);
            }
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            navigationHistory.Clear();
            var homePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            LoadDirectory(homePath);
        }
    }
}