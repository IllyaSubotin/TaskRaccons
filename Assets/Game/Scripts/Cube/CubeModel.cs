public class CubeModel
{
    public CubeValue Value;

    public CubeModel(CubeValue value)
    {
        Value = value;
    }

    public int GetNumericValue()
    {
        return (int)Value;
    }
}
