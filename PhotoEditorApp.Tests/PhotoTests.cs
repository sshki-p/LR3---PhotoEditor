using Microsoft.VisualStudio.TestTools.UnitTesting;
using PhotoEditorApp;
using System;

namespace PhotoEditorApp.Tests
{
    [TestClass]
    public class PhotoTests
    {
        [TestMethod]
        public void Constructor_SetsAllProperties()
        {
            Photo photo = new Photo("Nature", 100, 200, "nature.png");
            Assert.AreEqual("Nature", photo.Name);
            Assert.AreEqual(100, photo.Width);
            Assert.AreEqual(200, photo.Height);
            Assert.AreEqual("nature.png", photo.FilePath);
        }

        [TestMethod]
        public void Constructor_EmptyName_Throws()
        {
            Assert.ThrowsExactly<ArgumentException>(() => new Photo("", 100, 100, "photo.png"));
        }

        [TestMethod]
        public void Constructor_ZeroWidth_Throws()
        {
            Assert.ThrowsExactly<ArgumentException>(() => new Photo("Photo", 0, 100, "photo.png"));
        }

        [TestMethod]
        public void Constructor_NegativeHeight_Throws()
        {
            Assert.ThrowsExactly<ArgumentException>(() => new Photo("Photo", 100, -1, "photo.png"));
        }

        [TestMethod]
        public void Constructor_EmptyPath_Throws()
        {
            Assert.ThrowsExactly<ArgumentException>(() => new Photo("Photo", 100, 100, ""));
        }

        [TestMethod]
        public void ProjectState_NewProject_HasNoSelectedPhoto()
        {
            ProjectState state = new ProjectState();
            Assert.AreEqual(0, state.Photos.Count);
            Assert.AreEqual(-1, state.SelectedPhotoIndex);
        }
    }
}
