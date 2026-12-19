using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Windows.Media.Imaging;

namespace SalonKrasotyApp.Helpers
{
    public static class ImageHelper
    {
        public static BitmapImage Load(string path)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(path))
                {
                    string full = Path.IsPathRooted(path)
                        ? path
                        : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path.Trim());
                    if (File.Exists(full)) return FromUri(new Uri(full));
                }
            }
            catch { }
            return FromUri(new Uri("pack://application:,,,/Resources/beauty_logo.png"));
        }

        private static BitmapImage FromUri(Uri uri)
        {
            var b = new BitmapImage();
            b.BeginInit();
            b.UriSource = uri;
            b.CacheOption = BitmapCacheOption.OnLoad;
            b.EndInit();
            b.Freeze();
            return b;
        }
    }
}