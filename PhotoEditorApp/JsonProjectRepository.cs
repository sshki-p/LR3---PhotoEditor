namespace PhotoEditorApp
{
    /// <summary>Реализация хранения проекта в JSON через ProjectStorage.</summary>
    internal class JsonProjectRepository : IProjectRepository
    {
        public void Save(ProjectState state, string path)
        {
            ProjectStorage.Save(state, path);
        }

        public ProjectState Load(string path)
        {
            return ProjectStorage.Load(path);
        }
    }
}
