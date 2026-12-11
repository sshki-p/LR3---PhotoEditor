using SkiaSharp;
using System;
using System.IO;

namespace PhotoEditorApp
{
    /// <summary>Считывает изображение и формирует сведения об объекте Photo.</summary>
    internal class PhotoLoader
    {
        public static Photo Load(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Путь к фотографии не может быть пустым.", nameof(path));
            string fullPath = Path.GetFullPath(path);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException("Фотография не найдена.", fullPath);
            using SKBitmap bitmap = SKBitmap.Decode(fullPath)
                ?? throw new ArgumentException("Файл не является поддерживаемым изображением.", nameof(path));
            string name = Path.GetFileNameWithoutExtension(fullPath);
            return new Photo(name, bitmap.Width, bitmap.Height, fullPath);
        }
    }
}
