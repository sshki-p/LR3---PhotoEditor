using Microsoft.VisualStudio.TestTools.UnitTesting;
using PhotoEditorApp;
using SkiaSharp;
using System;
using System.IO;

namespace PhotoEditorApp.Tests
{
    [TestClass]
    public class ImageEditorTests
    {
        [TestMethod]
        public void ChangePixel_ChangesRequestedPixel()
        {
            using SKBitmap bitmap = new SKBitmap(10, 10);
            PhotoEditor.ChangePixel(bitmap, 4, 5, SKColors.Red);
            Assert.AreEqual(SKColors.Red, bitmap.GetPixel(4, 5));
        }

        [TestMethod]
        public void ChangePixel_OriginIsValid()
        {
            using SKBitmap bitmap = new SKBitmap(10, 10);
            PhotoEditor.ChangePixel(bitmap, 0, 0, SKColors.Blue);
            Assert.AreEqual(SKColors.Blue, bitmap.GetPixel(0, 0));
        }

        [TestMethod]
        public void ChangePixel_XOutside_Throws()
        {
            using SKBitmap bitmap = new SKBitmap(10, 10);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                PhotoEditor.ChangePixel(bitmap, 10, 5, SKColors.Red));
        }

        [TestMethod]
        public void ChangePixel_YOutside_Throws()
        {
            using SKBitmap bitmap = new SKBitmap(10, 10);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                PhotoEditor.ChangePixel(bitmap, 5, -1, SKColors.Red));
        }

        [TestMethod]
        public void Crop_ValidRectangle_ReturnsCorrectSizeAndPixel()
        {
            using SKBitmap bitmap = new SKBitmap(100, 100);
            bitmap.Erase(SKColors.White);
            bitmap.SetPixel(20, 30, SKColors.Red);
            using SKBitmap cropped = PhotoEditor.Crop(bitmap, 10, 20, 40, 30);
            Assert.AreEqual(40, cropped.Width);
            Assert.AreEqual(30, cropped.Height);
            Assert.AreEqual(SKColors.Red, cropped.GetPixel(10, 10));
        }

        [TestMethod]
        public void Crop_OutOfBounds_Throws()
        {
            using SKBitmap bitmap = new SKBitmap(100, 100);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                PhotoEditor.Crop(bitmap, 90, 90, 20, 20));
        }

        [TestMethod]
        public void Crop_ZeroWidth_Throws()
        {
            using SKBitmap bitmap = new SKBitmap(100, 100);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                PhotoEditor.Crop(bitmap, 0, 0, 0, 20));
        }

        [TestMethod]
        public void Crop_NegativeCoordinate_Throws()
        {
            using SKBitmap bitmap = new SKBitmap(100, 100);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                PhotoEditor.Crop(bitmap, -1, 0, 10, 20));
        }

        [TestMethod]
        [DataRow(90, 50, 100)]
        [DataRow(180, 100, 50)]
        [DataRow(270, 50, 100)]
        public void Rotate_AllowedAngles_ReturnCorrectSize(int angle, int expectedWidth, int expectedHeight)
        {
            using SKBitmap bitmap = new SKBitmap(100, 50);
            using SKBitmap rotated = PhotoEditor.Rotate(bitmap, angle);
            Assert.AreEqual(expectedWidth, rotated.Width);
            Assert.AreEqual(expectedHeight, rotated.Height);
        }

        [TestMethod]
        public void Rotate_UnknownAngle_Throws()
        {
            using SKBitmap bitmap = new SKBitmap(10, 20);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => PhotoEditor.Rotate(bitmap, 45));
        }

        [TestMethod]
        public void AddText_ChangesPixels()
        {
            using SKBitmap bitmap = new SKBitmap(200, 100);
            bitmap.Erase(SKColors.White);
            PhotoEditor.AddText(bitmap, "TEST", 10, 60, 40, SKColors.Black);
            bool changed = false;
            for (int x = 0; x < bitmap.Width; x++)
            {
                for (int y = 0; y < bitmap.Height; y++)
                {
                    if (bitmap.GetPixel(x, y) != SKColors.White)
                    {
                        changed = true;
                        break;
                    }
                }
                if (changed) break;
            }
            Assert.IsTrue(changed, "В изображении должны появиться пиксели текста.");
        }

        [TestMethod]
        public void AddText_Whitespace_Throws()
        {
            using SKBitmap bitmap = new SKBitmap(100, 100);
            Assert.ThrowsExactly<ArgumentException>(() =>
                PhotoEditor.AddText(bitmap, "   ", 10, 20, 12, SKColors.Red));
        }

        [TestMethod]
        public void AddText_InvalidSize_Throws()
        {
            using SKBitmap bitmap = new SKBitmap(100, 100);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                PhotoEditor.AddText(bitmap, "Hello", 10, 20, 0, SKColors.Red));
        }

        [TestMethod]
        public void AddText_InvalidCoordinate_Throws()
        {
            using SKBitmap bitmap = new SKBitmap(100, 100);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                PhotoEditor.AddText(bitmap, "Hello", 100, 20, 12, SKColors.Red));
        }

        [TestMethod]
        public void SaveImage_WritesValidPng()
        {
            string path = Path.Combine(Path.GetTempPath(), "photo_" + Guid.NewGuid().ToString("N") + ".png");
            try
            {
                using SKBitmap bitmap = new SKBitmap(20, 20);
                bitmap.Erase(SKColors.Blue);
                PhotoEditor.SaveImage(bitmap, path);
                Assert.IsTrue(File.Exists(path));
                using SKBitmap? loaded = SKBitmap.Decode(path);
                Assert.IsNotNull(loaded);
                Assert.AreEqual(20, loaded.Width);
                Assert.AreEqual(20, loaded.Height);
                Assert.AreEqual(SKColors.Blue, loaded.GetPixel(0, 0));
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [TestMethod]
        public void SaveImage_EmptyPath_Throws()
        {
            using SKBitmap bitmap = new SKBitmap(10, 10);
            Assert.ThrowsExactly<ArgumentException>(() => PhotoEditor.SaveImage(bitmap, ""));
        }
    }
}
