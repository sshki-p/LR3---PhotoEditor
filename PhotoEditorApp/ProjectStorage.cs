using System;
using System.IO;
using System.Text.Json;
using SkiaSharp;

namespace PhotoEditorApp
{
    /// <summary>
    /// Сохраняет проект в JSON и копии фотографий в папку рядом с JSON.
    /// При загрузке восстанавливает список фотографий и выбранный индекс.
    /// </summary>
    internal static class ProjectStorage
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public static string Serialize(ProjectState state)
        {
            ArgumentNullException.ThrowIfNull(state);
            return JsonSerializer.Serialize(state, Options);
        }

        public static void Save(ProjectState state, string path)
        {
            ArgumentNullException.ThrowIfNull(state);
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Укажите путь к JSON-файлу.", nameof(path));
            if (state.Photos is null || state.SelectedPhotoIndex < -1 ||
                state.SelectedPhotoIndex >= state.Photos.Count)
                throw new ArgumentException("Состояние проекта некорректно.", nameof(state));

            string projectPath = Path.GetFullPath(path);
            string projectDirectory = Path.GetDirectoryName(projectPath)!;
            Directory.CreateDirectory(projectDirectory);
            string assetsName = Path.GetFileNameWithoutExtension(projectPath) + "_files";
            string assetsDirectory = Path.Combine(projectDirectory, assetsName);
            Directory.CreateDirectory(assetsDirectory);

            // Копируем изображения, чтобы проект оставался рабочим после переноса
            // JSON-файла вместе с папкой <имя>_files на другой компьютер.
            ProjectState savedState = new ProjectState
            {
                SelectedPhotoIndex = state.SelectedPhotoIndex
            };

            for (int i = 0; i < state.Photos.Count; i++)
            {
                Photo photo = state.Photos[i] ?? throw new ArgumentException("Список содержит пустую фотографию.");
                using SKBitmap bitmap = SKBitmap.Decode(photo.FilePath)
                    ?? throw new FileNotFoundException("Невозможно прочитать фотографию: " + photo.FilePath, photo.FilePath);

                string name = $"photo_{i + 1:D3}.png";
                string imagePath = Path.Combine(assetsDirectory, name);
                PhotoEditor.SaveImage(bitmap, imagePath);

                string relativePath = Path.Combine(assetsName, name);
                savedState.Photos.Add(new Photo(photo.Name, bitmap.Width, bitmap.Height, relativePath));
            }

            File.WriteAllText(projectPath, Serialize(savedState));
        }

        public static ProjectState Load(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Укажите путь к JSON-файлу.", nameof(path));

            string projectPath = Path.GetFullPath(path);
            ProjectState state = JsonSerializer.Deserialize<ProjectState>(File.ReadAllText(projectPath), Options)
                ?? throw new JsonException("Не удалось восстановить проект.");

            if (state.Photos is null || state.SelectedPhotoIndex < -1 ||
                state.SelectedPhotoIndex >= state.Photos.Count)
                throw new JsonException("Недопустимый список фотографий или выбранный индекс.");

            string projectDirectory = Path.GetDirectoryName(projectPath)!;
            foreach (Photo photo in state.Photos)
            {
                if (photo is null || string.IsNullOrWhiteSpace(photo.FilePath))
                    throw new JsonException("Проект содержит фотографию без пути.");

                // Для старых JSON с абсолютными путями тоже работает.
                string imagePath = Path.IsPathRooted(photo.FilePath)
                    ? photo.FilePath
                    : Path.GetFullPath(Path.Combine(projectDirectory, photo.FilePath));
                if (!File.Exists(imagePath))
                    throw new FileNotFoundException("Не найдено изображение проекта: " + imagePath, imagePath);

                photo.FilePath = imagePath;
            }

            return state;
        }
    }
}
