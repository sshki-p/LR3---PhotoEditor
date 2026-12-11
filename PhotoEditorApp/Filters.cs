using PhotoEditorApp;
using SkiaSharp;
using System;

namespace PhotoEditorApp;

public class FilterService
{
    public static void Brighten(SKBitmap bitmap, int amount)
    {
        if (bitmap is null)
            throw new ArgumentNullException(nameof(bitmap));

        if (amount < 0 || amount > 255)
            throw new ArgumentOutOfRangeException("Значение увеличения велечины яркости выходит за рамки допустимого диапазона.");
        for (int x = 0; x < bitmap.Width; x++)
        {
            for (int y = 0; y < bitmap.Height; y++)
            {
                SKColor color = bitmap.GetPixel(x, y);

                byte red = (byte)Math.Min(color.Red + amount, 255);
                byte green = (byte)Math.Min(color.Green + amount, 255);
                byte blue = (byte)Math.Min(color.Blue + amount, 255);
                
                SKColor newColor = new SKColor(red, green, blue, color.Alpha);
                PhotoEditor.ChangePixel(bitmap, x, y, newColor);
            }
        }
    }

    public static void InvertColors(SKBitmap bitmap)
    {
        if (bitmap is null)
            throw new ArgumentNullException(nameof(bitmap));

        for (int x = 0; x < bitmap.Width; x++)
        {
            for (int y = 0; y < bitmap.Height; y++)
            {
                SKColor color = bitmap.GetPixel(x, y);
                
                byte invertedRed = (byte)(255 - color.Red);
                byte invertedGreen = (byte)(255 - color.Green);
                byte invertedBlue = (byte)(255 - color.Blue);
                

                SKColor invertedColor = new SKColor(invertedRed, invertedGreen, invertedBlue, color.Alpha);
                PhotoEditor.ChangePixel(bitmap, x, y, invertedColor);
             }
        }
    }

    public static void Grayscale(SKBitmap bitmap)
    {
        if (bitmap is null)
            throw new ArgumentNullException(nameof(bitmap));

        for (int x = 0; x < bitmap.Width; x++)
        {
            for (int y = 0; y < bitmap.Height; y++)
            {
                SKColor color = bitmap.GetPixel(x, y);
                byte averageColor = (byte)((color.Red + color.Green + color.Blue) / 3);
                byte grayRed = averageColor;
                byte grayGreen = averageColor;
                byte grayBlue = averageColor;

                SKColor GrayColors = new SKColor(grayRed, grayGreen, grayBlue, color.Alpha);
                PhotoEditor.ChangePixel(bitmap, x, y, GrayColors);
            }
        }
    }
}