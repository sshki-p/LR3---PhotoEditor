using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using PhotoEditorApp;
using SkiaSharp;

internal static class Program
{
    private static readonly string PhotoDirectory = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Photos"));

    private static void Main(string[] args)
    {
        ProjectState state = new ProjectState();
        IProjectRepository repository = new JsonProjectRepository();

        bool running = true;
        while (running)
        {
            PrintMenu();
            Console.Write("Выберите действие: ");
            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Некорректный ввод номера пункта.");
                continue;
            }

            try
            {
                switch (choice)
                {
                    case 1: // Загрузить фотографию
                    {
                        string path = ReadPath("Введите путь к фотографии: ");
                        Photo photo = PhotoLoader.Load(path);
                        state.Photos.Add(photo);
                        Console.WriteLine($"Добавлена фотография: {photo.Name} ({photo.Width} x {photo.Height}).");
                        break;
                    }
                    case 2: // Показать список
                    {
                        PrintPhotos(state);
                        break;
                    }
                    case 3: // Выбрать фотографию
                    {
                        PrintPhotos(state);
                        int index = ReadPhotoIndex(state, "Введите номер фотографии: ");
                        state.SelectedPhotoIndex = index;
                        Photo selected = state.Photos[index];
                        Console.WriteLine($"Выбрана фотография: {selected.Name}.");

                        Console.Write("Открыть фотографию для просмотра? (д/н): ");
                        if (string.Equals(Console.ReadLine()?.Trim(), "д", StringComparison.OrdinalIgnoreCase))
                        {
                            Process.Start(new ProcessStartInfo(selected.FilePath) { UseShellExecute = true });
                        }
                        break;
                    }
                    case 4: // Обрезка
                    {
                        Photo selected = RequireSelectedPhoto(state);
                        using SKBitmap bitmap = LoadBitmap(selected);
                        PrintCoordinateInfo(bitmap);
                        int x = ReadIntInRange("Введите координату X начала обрезки: ", 0, bitmap.Width - 1);
                        int y = ReadIntInRange("Введите координату Y начала обрезки: ", 0, bitmap.Height - 1);
                        Console.WriteLine($"От точки ({x}, {y}) можно обрезать максимум {bitmap.Width - x} x {bitmap.Height - y} пикселей.");
                        int width = ReadIntInRange("Введите ширину области: ", 1, bitmap.Width - x);
                        int height = ReadIntInRange("Введите высоту области: ", 1, bitmap.Height - y);
                        using SKBitmap cropped = PhotoEditor.Crop(bitmap, x, y, width, height);
                        SaveEditedPhoto(selected, cropped);
                        Console.WriteLine("Фотография обрезана и сохранена.");
                        break;
                    }
                    case 5: // Поворот
                    {
                        Photo selected = RequireSelectedPhoto(state);
                        using SKBitmap bitmap = LoadBitmap(selected);
                        int angle = ReadInt("Введите угол поворота (90, 180 или 270): ");
                        using SKBitmap rotated = PhotoEditor.Rotate(bitmap, angle);
                        SaveEditedPhoto(selected, rotated);
                        Console.WriteLine("Фотография повернута и сохранена.");
                        break;
                    }
                    case 6: // Изменить пиксель
                    {
                        Photo selected = RequireSelectedPhoto(state);
                        using SKBitmap bitmap = LoadBitmap(selected);
                        PrintCoordinateInfo(bitmap);
                        int x = ReadIntInRange("Введите координату X пикселя: ", 0, bitmap.Width - 1);
                        int y = ReadIntInRange("Введите координату Y пикселя: ", 0, bitmap.Height - 1);
                        SKColor color = ReadColor();
                        PhotoEditor.ChangePixel(bitmap, x, y, color);
                        SaveEditedPhoto(selected, bitmap);
                        Console.WriteLine("Цвет пикселя изменён и сохранён.");
                        break;
                    }
                    case 7: // Добавление текста
                    {
                        Photo selected = RequireSelectedPhoto(state);
                        using SKBitmap bitmap = LoadBitmap(selected);
                        string text = ReadRequiredLine("Введите текст надписи: ");
                        PrintCoordinateInfo(bitmap);
                        float x = ReadFloatInRange("Введите координату X текста: ", bitmap.Width);
                        float y = ReadFloatInRange("Введите координату Y текста: ", bitmap.Height);
                        float size = ReadFloat("Введите размер шрифта: ");
                        SKColor color = ReadColor();
                        PhotoEditor.AddText(bitmap, text, x, y, size, color);
                        SaveEditedPhoto(selected, bitmap);
                        Console.WriteLine("Текст добавлен и изображение сохранено.");
                        break;
                    }
                    case 8: // Фильтры
                    {
                        Photo selected = RequireSelectedPhoto(state);
                        using SKBitmap bitmap = LoadBitmap(selected);
                        Console.WriteLine("1. Осветление\n2. Инверсия цветов\n3. Обесцвечивание");
                        int filter = ReadInt("Выберите фильтр: ");
                        switch (filter)
                        {
                            case 1:
                                int amount = ReadInt("Введите величину осветления (0–255): ");
                                FilterService.Brighten(bitmap, amount);
                                break;
                            case 2:
                                FilterService.InvertColors(bitmap);
                                break;
                            case 3:
                                FilterService.Grayscale(bitmap);
                                break;
                            default:
                                throw new ArgumentOutOfRangeException(nameof(filter), "Неизвестный фильтр.");
                        }
                        SaveEditedPhoto(selected, bitmap);
                        Console.WriteLine("Фильтр применён и изображение сохранено.");
                        break;
                    }
                    case 9: // Коллаж из двух фотографий
                    {
                        if (state.Photos.Count < 2)
                            throw new InvalidOperationException("Для коллажа нужны как минимум две фотографии.");
                        PrintPhotos(state);
                        int firstIndex = ReadPhotoIndex(state, "Номер первой фотографии: ");
                        int secondIndex = ReadPhotoIndex(state, "Номер второй фотографии: ");
                        if (firstIndex == secondIndex)
                            throw new ArgumentException("Выберите две разные фотографии.");

                        Console.WriteLine("1. Горизонтальный коллаж\n2. Вертикальный коллаж");
                        int orientation = ReadInt("Выберите расположение: ");
                        using SKBitmap first = LoadBitmap(state.Photos[firstIndex]);
                        using SKBitmap second = LoadBitmap(state.Photos[secondIndex]);
                        using SKBitmap collage = orientation switch
                        {
                            1 => CollageService.CreateHorizontalCollage(first, second),
                            2 => CollageService.CreateVirticalCollage(first, second),
                            _ => throw new ArgumentOutOfRangeException(nameof(orientation), "Неизвестное расположение.")
                        };

                        string collagePath = CreateEditedPath();
                        PhotoEditor.SaveImage(collage, collagePath);
                        Photo created = new Photo($"Collage_{state.Photos.Count + 1}", collage.Width, collage.Height, collagePath);
                        state.Photos.Add(created);
                        state.SelectedPhotoIndex = state.Photos.Count - 1;
                        Console.WriteLine($"Коллаж создан, сохранён и выбран: {collagePath}");
                        break;
                    }
                    case 10: // Сохранить копию выбранного изображения
                    {
                        Photo selected = RequireSelectedPhoto(state);
                        using SKBitmap bitmap = LoadBitmap(selected);
                        string output = CreateEditedPath("saved");
                        PhotoEditor.SaveImage(bitmap, output);
                        Console.WriteLine($"Копия сохранена: {output}");
                        break;
                    }
                    case 11: // Сохранить проект
                    {
                        string projectPath = ReadPath("Введите путь к файлу проекта (.json): ");
                        if (!string.Equals(Path.GetExtension(projectPath), ".json", StringComparison.OrdinalIgnoreCase))
                            throw new ArgumentException("Укажите файл с расширением .json.");
                        repository.Save(state, projectPath);
                        Console.WriteLine($"Проект сохранён: {Path.GetFullPath(projectPath)}");
                        Console.WriteLine("Копии изображений находятся в папке рядом с JSON-файлом.");
                        break;
                    }
                    case 12: // Восстановить проект
                    {
                        string projectPath = ReadPath("Введите путь к сохранённому проекту (.json): ");
                        ProjectState restored = repository.Load(projectPath);
                        state = restored;
                        Console.WriteLine($"Проект восстановлен. Фотографий: {state.Photos.Count}.");
                        if (state.SelectedPhotoIndex >= 0)
                            Console.WriteLine($"Выбрана фотография: {state.Photos[state.SelectedPhotoIndex].Name}.");
                        break;
                    }
                    case 0:
                        running = false;
                        Console.WriteLine("До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неизвестный пункт меню.");
                        break;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Некорректный аргумент: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Ошибка файла: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Нет доступа к файлу: {ex.Message}");
            }
            catch (System.Text.Json.JsonException ex)
            {
                Console.WriteLine($"Ошибка файла проекта JSON: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("\n========== ФОТОРЕДАКТОР — ВАРИАНТ №1 ==========");
        Console.WriteLine("1. Загрузить фотографию");
        Console.WriteLine("2. Показать список фотографий");
        Console.WriteLine("3. Выбрать и посмотреть фотографию");
        Console.WriteLine("4. Обрезать фотографию");
        Console.WriteLine("5. Повернуть фотографию");
        Console.WriteLine("6. Изменить пиксель");
        Console.WriteLine("7. Добавить текст");
        Console.WriteLine("8. Применить фильтр");
        Console.WriteLine("9. Создать коллаж");
        Console.WriteLine("10. Сохранить изображение");
        Console.WriteLine("11. Сохранить проект");
        Console.WriteLine("12. Загрузить проект");
        Console.WriteLine("0. Выход");
    }

    private static void PrintPhotos(ProjectState state)
    {
        if (state.Photos.Count == 0)
        {
            Console.WriteLine("Список фотографий пуст.");
            return;
        }

        for (int i = 0; i < state.Photos.Count; i++)
        {
            Photo photo = state.Photos[i];
            string mark = state.SelectedPhotoIndex == i ? " [выбрана]" : "";
            Console.WriteLine($"{i + 1}. {photo.Name} — {photo.Width} x {photo.Height}; {photo.FilePath}{mark}");
        }
    }

    private static int ReadPhotoIndex(ProjectState state, string prompt)
    {
        if (state.Photos.Count == 0)
            throw new InvalidOperationException("Список фотографий пуст.");
        int number = ReadInt(prompt);
        if (number < 1 || number > state.Photos.Count)
            throw new ArgumentOutOfRangeException(nameof(number), "Фотографии с таким номером нет.");
        return number - 1;
    }

    private static Photo RequireSelectedPhoto(ProjectState state)
    {
        if (state.SelectedPhotoIndex < 0 || state.SelectedPhotoIndex >= state.Photos.Count)
            throw new InvalidOperationException("Сначала выберите фотографию в пункте 3.");
        return state.Photos[state.SelectedPhotoIndex];
    }

    private static SKBitmap LoadBitmap(Photo photo)
    {
        return SKBitmap.Decode(photo.FilePath)
            ?? throw new FileNotFoundException("Не удалось загрузить изображение: " + photo.FilePath, photo.FilePath);
    }

    private static void SaveEditedPhoto(Photo photo, SKBitmap bitmap)
    {
        string path = CreateEditedPath();
        PhotoEditor.SaveImage(bitmap, path);
        photo.FilePath = path;
        photo.Width = bitmap.Width;
        photo.Height = bitmap.Height;
    }

    private static string CreateEditedPath(string prefix = "edit")
    {
        Directory.CreateDirectory(PhotoDirectory);
        return Path.Combine(PhotoDirectory, $"{prefix}_{Guid.NewGuid():N}.png");
    }

    private static void PrintCoordinateInfo(SKBitmap bitmap)
    {
        Console.WriteLine($"Размер изображения: {bitmap.Width} x {bitmap.Height} пикселей.");
        Console.WriteLine($"Допустимые координаты: X от 0 до {bitmap.Width - 1}; Y от 0 до {bitmap.Height - 1}.");
        Console.WriteLine("Начало координат (0, 0) находится в левом верхнем углу.");
    }

    private static int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
                throw new EndOfStreamException("Ввод завершён.");
            if (int.TryParse(input, out int number) && number >= min && number <= max)
                return number;
            Console.WriteLine($"Недопустимое значение. Введите целое число от {min} до {max}.");
        }
    }

    private static float ReadFloatInRange(string prompt, int maxExclusive)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
                throw new EndOfStreamException("Ввод завершён.");

            string numberText = input.Trim().Replace(',', '.');
            if (float.TryParse(numberText, NumberStyles.Float, CultureInfo.InvariantCulture, out float value) &&
                float.IsFinite(value) && value >= 0 && value < maxExclusive)
                return value;

            Console.WriteLine($"Недопустимая координата. Введите число от 0 до {maxExclusive} (не включая {maxExclusive}).");
        }
    }

    private static string ReadPath(string prompt)
    {
        string value = ReadRequiredLine(prompt).Trim().Trim('"');
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Путь не может быть пустым.");
        return value;
    }

    private static string ReadRequiredLine(string prompt)
    {
        Console.Write(prompt);
        string? value = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Значение не может быть пустым.");
        return value;
    }

    private static int ReadInt(string prompt)
    {
        string value = ReadRequiredLine(prompt);
        if (!int.TryParse(value, out int result))
            throw new FormatException("Введите целое число.");
        return result;
    }

    private static float ReadFloat(string prompt)
    {
        string value = ReadRequiredLine(prompt);
        bool valid = float.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out float result) ||
                     float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
        if (!valid || !float.IsFinite(result))
            throw new FormatException("Введите корректное дробное число.");
        return result;
    }

    private static SKColor ReadColor()
    {
        Console.WriteLine("Выберите цвет: 1 — чёрный, 2 — белый, 3 — красный, 4 — зелёный, 5 — синий.");
        int choice = ReadInt("Номер цвета: ");
        return choice switch
        {
            1 => SKColors.Black,
            2 => SKColors.White,
            3 => SKColors.Red,
            4 => SKColors.Green,
            5 => SKColors.Blue,
            _ => throw new ArgumentOutOfRangeException(nameof(choice), "Неизвестный цвет.")
        };
    }
}
