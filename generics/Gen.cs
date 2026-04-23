public class Gen<T>
{
    private T data;

    public Gen(T data)
    {
        this.data = data;
    }

    public T GetData()
    {
        return data;
    }

    public T Add(T a, T b)
    {
        return default(T);
    }


}