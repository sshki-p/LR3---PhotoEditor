using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using SkiaSharp;

namespace PhotoEditorApp
{
    internal class ProjectState
    {
        public List<Photo> Photos { get; set; } = new List<Photo>();
        public int SelectedPhotoIndex { get; set; } = -1;
    }
}
