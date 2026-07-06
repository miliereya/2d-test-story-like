using System;

public static class WorldEvents
{
    public static event Action<string> PropActivated;

    public static void RaisePropActivated(string propId)
    {
        PropActivated?.Invoke(propId);
    }
}