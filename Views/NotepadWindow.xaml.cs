using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace PindikOS2
{
    public partial class NotepadWindow : Window
    {
        private string currentFilePath = "";

        public NotepadWindow()
        {
            InitializeComponent();
        }

        private void TextArea_Loaded(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            TextArea.Focus();
            TextArea.TextChanged += TextArea_TextChanged;
            UpdateLineColumn();
        }

        private void TextArea_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateLineColumn();
        }

        private void UpdateLineColumn()
        {
            var lines = TextArea.LineCount;
            var column = TextArea.GetLineIndexFromCharacterIndex(TextArea.CaretIndex);
            var line = TextArea.GetLineStartIndexFromCharetIndex(TextArea.CaretIndex);

            LineCountText.Text = lines.ToString();
            ColumnCountText.Text = (TextArea.CaretIndex - line + 1).ToString();
        }

        private void NewButton_Click(object sender, RoutedEventArgs e)
        {
            if (TextArea.Text.Length > 0)
            {
                var result = MessageBox.Show("Kaydedilmemiş değişiklikler var. Devam et?",
                    "Not Defteri", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result != MessageBoxResult.Yes)
                    return;
            }

            TextArea.Clear();
            currentFilePath = "";
            this.Title = "Not Defteri";
        }

        private void OpenButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    TextArea.Text = File.ReadAllText(dialog.FileName);
                    currentFilePath = dialog.FileName;
                    this.Title = $"Not Defteri - {Path.GetFileName(dialog.FileName)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata: {ex.Message}", "Not Defteri", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                var dialog = new SaveFileDialog
                {
                    Filter = "Metin Dosyaları (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*"
                };

                if (dialog.ShowDialog() == true)
                {
                    try
                    {
                        File.WriteAllText(dialog.FileName, TextArea.Text);
                        currentFilePath = dialog.FileName;
                        this.Title = $"Not Defteri - {Path.GetFileName(dialog.FileName)}";
                        MessageBox.Show("Dosya kaydedildi!", "Not Defteri", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Hata: {ex.Message}", "Not Defteri", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                try
                {
                    File.WriteAllText(currentFilePath, TextArea.Text);
                    MessageBox.Show("Dosya kaydedildi!", "Not Defteri", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hata: {ex.Message}", "Not Defteri", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}