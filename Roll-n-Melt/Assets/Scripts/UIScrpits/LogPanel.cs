using UnityEngine;
using TMPro;

public class LogPanel : MonoBehaviour
{
    protected static LogPanel current;

    public TextMeshProUGUI logText;

    void Awake()
    {
        current = this;
    }

    public static void Write(string message)
    {
        current.logText.text = message + "\n";
    }
}
