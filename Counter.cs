namespace HTDarsi15;

public class Counter
{
    private int _value;
    public Counter(int value)
    {
        _value=value;
    }
    public void Decrement()
    {
        if (_value >0)
        {
            _value--;
        }
    }
    public void Reset()
    {
        _value=0;
    }
    public int PrintValue()
    {
        return _value;
    }
}
