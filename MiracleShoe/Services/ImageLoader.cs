using System.IO;
using System.Windows.Media.Imaging;

namespace MiracleShoe.Services;

public static class ImageLoader
{
    private const string PlaceholderUri = "pack://application:,,,/Resources/picture.png";

    private static readonly Dictionary<string, BitmapImage> Cache = new Dictionary<string, BitmapImage>();

    public static BitmapImage Load(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return LoadPlaceholder();
        }

        string path = Path.Combine(AppContext.BaseDirectory, "Images", fileName);

        if (!File.Exists(path))
        {
            return LoadPlaceholder();
        }

        if (Cache.TryGetValue(path, out BitmapImage? cachedImage))
        {
            return cachedImage;
        }

        try
        {
            BitmapImage image = CreateImage(new Uri(path, UriKind.Absolute));
            Cache[path] = image;
            return image;
        }
        catch (Exception)
        {
            return LoadPlaceholder();
        }
    }

    private static BitmapImage LoadPlaceholder()
    {
        if (Cache.TryGetValue(PlaceholderUri, out BitmapImage? cachedImage))
        {
            return cachedImage;
        }

        BitmapImage image = CreateImage(new Uri(PlaceholderUri, UriKind.Absolute));
        Cache[PlaceholderUri] = image;
        return image;
    }

    private static BitmapImage CreateImage(Uri uri)
    {
        BitmapImage image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.DecodePixelWidth = 400;
        image.UriSource = uri;
        image.EndInit();
        image.Freeze();
        return image;
    }
}