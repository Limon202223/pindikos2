using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace PindikOS2
{
    public partial class GalleryWindow : Window
    {
        private List<string> imageFiles = new List<string>();
        private int currentImageIndex = 0;

        public GalleryWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Varsayılan Resimler klasörünü aç
            var picturesFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            LoadImagesFromFolder(picturesFolder);
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Resim Dosyaları (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tüm Dosyalar (*.*)|*.*",
                Multiselect = true
            };

            if (dialog.ShowDialog() == true)
            {
                imageFiles = dialog.FileNames.ToList();
                if (imageFiles.Count > 0)
                {
                    currentImageIndex = 0;
                    DisplayImage();
                }
            }
        }

        private void LoadImagesFromFolder(string folderPath)
        {
            try
            {
                var extensions = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };
                var di = new DirectoryInfo(folderPath);
                imageFiles = di.GetFiles("*.*")
                    .Where(f => extensions.Contains(f.Extension.ToLower()))
                    .Select(f => f.FullName)
                    .ToList();

                if (imageFiles.Count > 0)
                {
                    currentImageIndex = 0;
                    DisplayImage();
                }
                else
                {
                    StatusText.Text = "Bu klasörde resim bulunamadı.";
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Hata: {ex.Message}";
            }
        }

        private void DisplayImage()
        {
            if (imageFiles.Count == 0)
                return;

            try
            {
                var imagePath = imageFiles[currentImageIndex];
                var bitmap = new BitmapImage(new Uri(imagePath));
                ImageDisplay.Source = bitmap;

                ImageInfo.Text = $"{currentImageIndex + 1}/{imageFiles.Count} - {Path.GetFileName(imagePath)}";
                StatusText.Text = $"Görüntüleniyor: {Path.GetFileName(imagePath)}";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Resim yüklenemedi: {ex.Message}";
            }
        }

        private void Previous_Click(object sender, RoutedEventArgs e)
        {
            if (imageFiles.Count > 0)
            {
                currentImageIndex--;
                if (currentImageIndex < 0)
                    currentImageIndex = imageFiles.Count - 1;

                DisplayImage();
            }
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (imageFiles.Count > 0)
            {
                currentImageIndex++;
                if (currentImageIndex >= imageFiles.Count)
                    currentImageIndex = 0;

                DisplayImage();
            }
        }
    }
}