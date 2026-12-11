using System;

namespace PhotoEditorApp
{
    internal class Photo
    {
        private string name;
        private int height;
        private int width;
        private string filePath;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Поле имени фотографии не может быть пустым.");
                name = value;
            }
        }
        public int Height
        {
            get
            {
                return height;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Высота фотографии не может быть равна 0 или быть отрицательной.");
                height = value;
            }
        }
        public int Width
        {
            get
            {
                return width;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Ширина фотографии не может быть равна 0 или быть отрицательной.");
                width = value;
            }
        }
        public string FilePath
        {
            get
            {
                return filePath;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Поле пути к фалу не может быть пустым.");
                filePath = value;
            }
        }
        public Photo(string name, int width, int height, string filePath)
        {
            Name = name;
            Width = width;
            Height = height;
            FilePath = filePath;
        }
    }
}
