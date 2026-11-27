using UnityEngine;

public class Dialogue
{
    public string Name;
    public int Price = 0;
    public string dialogue;
    public float displayTime;

    public Dialogue()
    {
        Name = "Empty";
        dialogue = "Empty";
        displayTime = 10f;
    }

    public Dialogue(string _display, string _dialogue, float _time)
    {
        Name = _display;
        dialogue = _dialogue;
        displayTime = _time;
    }
}
