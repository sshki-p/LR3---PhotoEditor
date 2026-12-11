namespace PhotoEditorApp
{
    /// <summary>Интерфейс хранения проекта: позволяет менять способ сохранения.</summary>
    internal interface IProjectRepository
    {
        void Save(ProjectState state, string path);
        ProjectState Load(string path);
    }
}
