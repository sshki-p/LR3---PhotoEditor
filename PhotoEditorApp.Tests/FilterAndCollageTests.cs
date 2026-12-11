using Microsoft.VisualStudio.TestTools.UnitTesting;
using PhotoEditorApp;
using SkiaSharp;
using System;

namespace PhotoEditorApp.Tests
{
    [TestClass]
    public class FilterTests
    {
        [TestMethod]
        public void Brighten_AddsAmountToRgb()
        {
            using SKBitmap bitmap = new SKBitmap(1, 1);
            bitmap.SetPixel(0, 0, new SKColor(100, 110, 120));
            FilterService.Brighten(bitmap, 20);
            Assert.AreEqual(new SKColor(120, 130, 140), bitmap.GetPixel(0, 0));
        }

        [TestMethod]
        public void Brighten_StopsAt255()
        {
            using SKBitmap bitmap = new SKBitmap(1, 1);
            bitmap.SetPixel(0, 0, new SKColor(250, 240, 230));
            FilterService.Brighten(bitmap, 30);
            Assert.AreEqual(new SKColor(255, 255, 255), bitmap.GetPixel(0, 0));
        }

        [TestMethod]
        public void Brighten_AmountOutsideRange_Throws()
        {
            using SKBitmap bitmap = new SKBitmap(1, 1);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FilterService.Brighten(bitmap, 256));
        }

        [TestMethod]
        public void InvertColors_InvertsChannels()
        {
            using SKBitmap bitmap = new SKBitmap(1, 1);
            bitmap.SetPixel(0, 0, new SKColor(10, 20, 30));
            FilterService.InvertColors(bitmap);
            Assert.AreEqual(new SKColor(245, 235, 225), bitmap.GetPixel(0, 0));
        }

        [TestMethod]
        public void Grayscale_SetsEqualChannels()
        {
            using SKBitmap bitmap = new SKBitmap(1, 1);
            bitmap.SetPixel(0, 0, new SKColor(10, 40, 70));
            FilterService.Grayscale(bitmap);
            Assert.AreEqual(new SKColor(40, 40, 40), bitmap.GetPixel(0, 0));
        }
    }

    [TestClass]
    public class CollageTests
    {
        [TestMethod]
        public void HorizontalCollage_AddsWidthsAndKeepsMaxHeight()
        {
            using SKBitmap first = new SKBitmap(100, 50);
            using SKBitmap second = new SKBitmap(80, 60);
            first.Erase(SKColors.Red);
            second.Erase(SKColors.Blue);
            using SKBitmap collage = CollageService.CreateHorizontalCollage(first, second);
            Assert.AreEqual(180, collage.Width);
            Assert.AreEqual(60, collage.Height);
            Assert.AreEqual(SKColors.Red, collage.GetPixel(0, 0));
            Assert.AreEqual(SKColors.Blue, collage.GetPixel(100, 0));
        }

        [TestMethod]
        public void VerticalCollage_AddsHeightsAndKeepsMaxWidth()
        {
            using SKBitmap first = new SKBitmap(100, 50);
            using SKBitmap second = new SKBitmap(80, 60);
            first.Erase(SKColors.Red);
            second.Erase(SKColors.Blue);
            using SKBitmap collage = CollageService.CreateVirticalCollage(first, second);
            Assert.AreEqual(100, collage.Width);
            Assert.AreEqual(110, collage.Height);
            Assert.AreEqual(SKColors.Red, collage.GetPixel(0, 0));
            Assert.AreEqual(SKColors.Blue, collage.GetPixel(0, 50));
        }

        [TestMethod]
        public void HorizontalCollage_MissingFirstImage_Throws()
        {
            using SKBitmap second = new SKBitmap(10, 10);
            Assert.ThrowsExactly<ArgumentNullException>(() =>
                CollageService.CreateHorizontalCollage(null!, second));
        }
    }
}
