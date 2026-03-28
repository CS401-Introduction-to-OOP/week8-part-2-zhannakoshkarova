namespace week_8_pt2;

public class ResourceManager<T> where T: Resource
{
    private readonly List<T> _resources = new List<T>();

    public void AddResource(T resource)
    {
        _resources.Add(resource);
    }

    public void OpenAll()
    {
        foreach (var resource in _resources)
        {
            resource.Open();
        }
    }

    public void CloseAll()
    {
        foreach (var resource in _resources)
        {
            resource.Close();
        }
    }
}