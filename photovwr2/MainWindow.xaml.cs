using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace PhotoSlider
{
    public partial class MainWindow : Window
    {
        private List<string> photos = new List<string>();
        private int currentIndex = 0;
        private Point mouseStart;

        public MainWindow()
        {
            InitializeComponent();
            LoadPhotos();
            ShowPhoto();
        }

        private void LoadPhotos()
        {
            string photoDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Photos");
            if (!Directory.Exists(photoDir))
                Directory.CreateDirectory(photoDir);

            photos = new List<string>(Directory.GetFiles(photoDir, "*.png"));
        }

        private void ShowPhoto()
        {
            if (photos.Count == 0) return;
            var bitmap = new BitmapImage(new Uri(photos[currentIndex]));
            PhotoDisplay.Source = bitmap;
        }

        private void SlideToPhoto(int newIndex, bool forward = true)
        {
            if (photos.Count == 0) return;

            var bitmap = new BitmapImage(new Uri(photos[newIndex]));
            PhotoDisplayBack.Source = bitmap;
            PhotoDisplayBack.Visibility = Visibility.Visible;

            double width = this.ActualWidth;
            if (width == 0) width = 800;

            double offset = forward ? width : -width;

            // начальные позиции
            PhotoDisplay.Margin = new Thickness(0);
            PhotoDisplayBack.Margin = new Thickness(offset, 0, -offset, 0);

            var animOut = new ThicknessAnimation
            {
                To = new Thickness(-offset, 0, offset, 0),
                Duration = TimeSpan.FromMilliseconds(400),
                FillBehavior = FillBehavior.Stop
            };

            var animIn = new ThicknessAnimation
            {
                To = new Thickness(0),
                Duration = TimeSpan.FromMilliseconds(400),
                FillBehavior = FillBehavior.Stop
            };

            // Когда анимация закончилась — меняем местами изображения
            animIn.Completed += (s, e) =>
            {
                currentIndex = newIndex;

                // Сохраняем новое изображение как основное
                PhotoDisplay.Source = PhotoDisplayBack.Source;
                PhotoDisplay.Margin = new Thickness(0);
                PhotoDisplayBack.Visibility = Visibility.Collapsed;
                PhotoDisplayBack.Source = null;
            };

            PhotoDisplay.BeginAnimation(MarginProperty, animOut);
            PhotoDisplayBack.BeginAnimation(MarginProperty, animIn);
        }


        private void NextPhoto()
        {
            int nextIndex = (currentIndex + 1) % photos.Count;
            SlideToPhoto(nextIndex, forward: true);
        }

        private void PreviousPhoto()
        {
            int prevIndex = (currentIndex - 1 + photos.Count) % photos.Count;
            SlideToPhoto(prevIndex, forward: false);
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            mouseStart = e.GetPosition(this);
        }

        private void Window_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Point mouseEnd = e.GetPosition(this);
            double dx = mouseEnd.X - mouseStart.X;

            if (Math.Abs(dx) > 100) // чувствительность свайпа
            {
                if (dx < 0) NextPhoto();
                else PreviousPhoto();
            }
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                Application.Current.Shutdown();
            }
        }
    }
}
