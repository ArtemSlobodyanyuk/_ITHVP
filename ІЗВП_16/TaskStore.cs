using System.Text.Json;

namespace TaskManager;

internal sealed class TaskStore(string filePath)
{
    public TaskItem[]? Load()
    {
        try
        {
            using var file = File.OpenRead(filePath);
            var tasks = JsonSerializer.Deserialize<TaskItem[]>(file);
            if (tasks is null || tasks.Any(task => string.IsNullOrWhiteSpace(task?.Title)))
                throw new JsonException("Файл має містити список завдань із назвами.");

            return tasks;
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (DirectoryNotFoundException)
        {
            return null;
        }
    }

    public void Save(IEnumerable<TaskItem> tasks)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        string tempPath = $"{filePath}.{Guid.NewGuid():N}.tmp";

        try
        {
            using (var file = File.Create(tempPath))
                JsonSerializer.Serialize(file, tasks);

            File.Move(tempPath, filePath, overwrite: true);
        }
        finally
        {
            File.Delete(tempPath);
        }
    }
}
