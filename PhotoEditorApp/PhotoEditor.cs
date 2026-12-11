using SkiaSharp;
using System;
using System.IO;

namespace PhotoEditorApp
{
    /// <summary>Редактирование и сохранение изображений с помощью SkiaSharp.</summary>
    internal class PhotoEditor
    {
        /// <summary>Заменяет цвет одного пикселя по координатам от нуля.</summary>
        public static void ChangePixel(SKBitmap bitmap, int x, int y, SKColor color)
        {
            ArgumentNullException.ThrowIfNull(bitmap);
            if (x < 0 || x >= bitmap.Width)
                throw new ArgumentOutOfRangeException(nameof(x), "Координата X выходит за границы изображения.");
            if (y < 0 || y >= bitmap.Height)
                throw new ArgumentOutOfRangeException(nameof(y), "Координата Y выходит за границы изображения.");
            bitmap.SetPixel(x, y, color);
        }

        /// <summary>Сохраняет SKBitmap как PNG в заданный файл.</summary>
        public static void SaveImage(SKBitmap bitmap, string outputPath)
        {
            ArgumentNullException.ThrowIfNull(bitmap);
            if (string.IsNullOrWhiteSpace(outputPath))
                throw new ArgumentException("Путь сохранения не может быть пустым.", nameof(outputPath));

            string fullPath = Path.GetFullPath(outputPath);
            string directory = Path.GetDirectoryName(fullPath)!;
            Directory.CreateDirectory(directory);
            using SKImage image = SKImage.FromBitmap(bitmap);
            using SKData data = image.Encode(SKEncodedImageFormat.Png, 100)
                ?? throw new IOException("Не удалось закодировать изображение в PNG.");
            using FileStream stream = File.Create(fullPath);
            data.SaveTo(stream);
        }

        /// <summary>Возвращает новый SKBitmap с прямоугольной областью исходного.</summary>
        public static SKBitmap Crop(SKBitmap bitmap, int x, int y, int width, int height)
        {
            ArgumentNullException.ThrowIfNull(bitmap);
            if (x < 0)
                throw new ArgumentOutOfRangeException(nameof(x));
            if (y < 0)
                throw new ArgumentOutOfRangeException(nameof(y));
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));
            if (width > bitmap.Width || height > bitmap.Height ||
                x > bitmap.Width - width || y > bitmap.Height - height)
                throw new ArgumentOutOfRangeException(nameof(width), "Область обрезки выходит за границы изображения.");

            SKBitmap result = new SKBitmap(width, height);
            using SKCanvas canvas = new SKCanvas(result);
            SKRect source = new SKRect(x, y, x + width, y + height);
            SKRect destination = new SKRect(0, 0, width, height);
            canvas.DrawBitmap(bitmap, source, destination);
            return result;
        }

        /// <summary>Возвращает новое изображение, повернутое на 90, 180 или 270 градусов.</summary>
        public static SKBitmap Rotate(SKBitmap bitmap, int angle)
        {
            ArgumentNullException.ThrowIfNull(bitmap);
            if (angle != 90 && angle != 180 && angle != 270)
                throw new ArgumentOutOfRangeException(nameof(angle), "Допускаются углы 90, 180 и 270 градусов.");

            int width = (angle == 90 || angle == 270) ? bitmap.Height : bitmap.Width;
            int height = (angle == 90 || angle == 270) ? bitmap.Width : bitmap.Height;

            SKBitmap result = new SKBitmap(width, height);
            using SKCanvas canvas = new SKCanvas(result);
            if (angle == 90)
                canvas.Translate(bitmap.Height, 0);
            else if (angle == 180)
                canvas.Translate(bitmap.Width, bitmap.Height);
            else
                canvas.Translate(0, bitmap.Width);
            canvas.RotateDegrees(angle);
            canvas.DrawBitmap(bitmap, 0, 0);
            return result;
        }

        /// <summary>Добавляет текст на переданный SKBitmap без изменения его размеров.</summary>
        public static void AddText(SKBitmap bitmap, string text, float x, float y, float size, SKColor color)
        {
            ArgumentNullException.ThrowIfNull(bitmap);
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Текст не может быть пустым.", nameof(text));
            if (!float.IsFinite(size) || size <= 0)
                throw new ArgumentOutOfRangeException(nameof(size), "Размер шрифта должен быть положительным.");
            if (!float.IsFinite(x) || x < 0 || x >= bitmap.Width)
                throw new ArgumentOutOfRangeException(nameof(x));
            if (!float.IsFinite(y) || y < 0 || y >= bitmap.Height)
                throw new ArgumentOutOfRangeException(nameof(y));

            using SKPaint paint = new SKPaint();
            paint.Color = color;
            paint.IsAntialias = true;
            using SKFont font = new SKFont();
            font.Size = size;
            using SKCanvas canvas = new SKCanvas(bitmap);
            canvas.DrawText(text, x, y, font, paint);
        }
    }
}
