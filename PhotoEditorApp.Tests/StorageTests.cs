using Microsoft.VisualStudio.TestTools.UnitTesting;
using PhotoEditorApp;
using SkiaSharp;
using System;
using System.IO;
using System.Text.Json;

namespace PhotoEditorApp.Tests
{
    [TestClass]
    public class StorageTests
    {
        [TestMethod]
        public void PhotoLoader_ReadsImageMetadata()
        {
            string folder = CreateFolder();
            try
            {
                string imagePath = Path.Combine(folder, "nature.png");
                using (SKBitmap bitmap = new SKBitmap(30, 40))
                    PhotoEditor.SaveImage(bitmap, imagePath);
                Photo photo = PhotoLoader.Load(imagePath);
                Assert.AreEqual("nature", photo.Name);
                Assert.AreEqual(30, photo.Width);
                Assert.AreEqual(40, photo.Height);
                Assert.AreEqual(imagePath, photo.FilePath);
            }
            finally { Directory.Delete(folder, recursive: true); }
        }

        [TestMethod]
        public void PhotoLoader_MissingFile_Throws()
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".png");
            Assert.ThrowsExactly<FileNotFoundException>(() => PhotoLoader.Load(path));
        }

        [TestMethod]
        public void ProjectStorage_SaveAndLoad_KeepsPhotosAndSelectedIndex()
        {
            string folder = CreateFolder();
            try
            {
                string original1 = Path.Combine(folder, "first.png");
                string original2 = Path.Combine(folder, "second.png");
                using (SKBitmap image1 = new SKBitmap(4, 3))
                {
                    image1.Erase(SKColors.Red);
                    PhotoEditor.SaveImage(image1, original1);
                }
                using (SKBitmap image2 = new SKBitmap(2, 5))
                {
                    image2.Erase(SKColors.Green);
                    PhotoEditor.SaveImage(image2, original2);
                }
                ProjectState state = new ProjectState();
                state.Photos.Add(new Photo("First", 4, 3, original1));
                state.Photos.Add(new Photo("Second", 2, 5, original2));
                state.SelectedPhotoIndex = 1;
                string jsonPath = Path.Combine(folder, "my-project.json");
                IProjectRepository repository = new JsonProjectRepository();
                repository.Save(state, jsonPath);

                File.Delete(original1);
                File.Delete(original2);
                ProjectState restored = repository.Load(jsonPath);

                Assert.AreEqual(2, restored.Photos.Count);
                Assert.AreEqual(1, restored.SelectedPhotoIndex);
                Assert.AreEqual("First", restored.Photos[0].Name);
                Assert.AreEqual("Second", restored.Photos[1].Name);
                Assert.AreEqual(4, restored.Photos[0].Width);
                Assert.AreEqual(5, restored.Photos[1].Height);
                Assert.IsTrue(File.Exists(restored.Photos[0].FilePath));
                using SKBitmap? loaded = SKBitmap.Decode(restored.Photos[0].FilePath);
                Assert.IsNotNull(loaded);
                Assert.AreEqual(SKColors.Red, loaded.GetPixel(0, 0));
            }
            finally { Directory.Delete(folder, recursive: true); }
        }

        [TestMethod]
        public void ProjectStorage_EmptyProject_RoundTrips()
        {
            string folder = CreateFolder();
            try
            {
                string path = Path.Combine(folder, "empty.json");
                ProjectStorage.Save(new ProjectState(), path);
                ProjectState loaded = ProjectStorage.Load(path);
                Assert.AreEqual(0, loaded.Photos.Count);
                Assert.AreEqual(-1, loaded.SelectedPhotoIndex);
            }
            finally { Directory.Delete(folder, recursive: true); }
        }

        [TestMethod]
        public void ProjectStorage_InvalidJson_Throws()
        {
            string folder = CreateFolder();
            try
            {
                string path = Path.Combine(folder, "invalid.json");
                File.WriteAllText(path, "{ this is not valid json }");
                Assert.ThrowsExactly<JsonException>(() => ProjectStorage.Load(path));
            }
            finally { Directory.Delete(folder, recursive: true); }
        }

        [TestMethod]
        public void ProjectStorage_MissingImage_Throws()
        {
            string folder = CreateFolder();
            try
            {
                string path = Path.Combine(folder, "missing.json");
                ProjectState state = new ProjectState();
                state.Photos.Add(new Photo("Missing", 10, 10, "no-image.png"));
                File.WriteAllText(path, ProjectStorage.Serialize(state));
                Assert.ThrowsExactly<FileNotFoundException>(() => ProjectStorage.Load(path));
            }
            finally { Directory.Delete(folder, recursive: true); }
        }

        [TestMethod]
        public void ProjectStorage_InvalidSelectedIndex_Throws()
        {
            ProjectState state = new ProjectState { SelectedPhotoIndex = 1 };
            string folder = CreateFolder();
            try
            {
                Assert.ThrowsExactly<ArgumentException>(() =>
                    ProjectStorage.Save(state, Path.Combine(folder, "invalid.json")));
            }
            finally { Directory.Delete(folder, recursive: true); }
        }

        [TestMethod]
        public void ProjectStorage_NullState_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => ProjectStorage.Serialize(null!));
        }

        private static string CreateFolder()
        {
            string path = Path.Combine(Path.GetTempPath(), "PhotoEditorTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(path);
            return path;
        }
    }
}
