using SkiaSharp;
using System;

namespace PhotoEditorApp
{
    internal class CollageService
    {
        public static SKBitmap CreateHorizontalCollage(SKBitmap bitmap1, SKBitmap bitmap2)
        {
            if (bitmap1 is null)
                throw new ArgumentNullException(nameof(bitmap1));
            if (bitmap2 is null)
                throw new ArgumentNullException(nameof(bitmap2));

            int collageWidth = bitmap1.Width + bitmap2.Width;
            int collageHeight = Math.Max(bitmap1.Height, bitmap2.Height);

            SKBitmap horizontalCollage = new SKBitmap(collageWidth, collageHeight);
            using SKCanvas canvas = new SKCanvas(horizontalCollage);
            canvas.DrawBitmap(bitmap1, 0, 0);
            canvas.DrawBitmap(bitmap2, bitmap1.Width, 0);

            return horizontalCollage;
        }

        public static SKBitmap CreateVirticalCollage(SKBitmap bitmap1, SKBitmap bitmap2)
        {
            if (bitmap1 is null)
                throw new ArgumentNullException(nameof(bitmap1));
            if (bitmap2 is null)
                throw new ArgumentNullException(nameof(bitmap2));

            int collageWidht = Math.Max(bitmap1.Width, bitmap2.Width);
            int collageHeight = bitmap1.Height + bitmap2.Height;

            SKBitmap verticalCollage = new SKBitmap(collageWidht, collageHeight);
            using SKCanvas canvas = new SKCanvas(verticalCollage);

            canvas.DrawBitmap(bitmap1, 0, 0);
            canvas.DrawBitmap(bitmap2, 0, bitmap1.Height);

            return verticalCollage;
        }
    }
}
