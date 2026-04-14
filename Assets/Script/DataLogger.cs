using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class DataLogger : MonoBehaviour
{
    private int clickCount = 0;
    private float timeSpent = 0f;
    private List<string> logs = new List<string>();

    void Update()
    {
        timeSpent += Time.deltaTime;

        if (Time.frameCount % 60 == 0)
        {
            logs.Add("Position: " + transform.position);
        }
    }

    public void RegisterClick(string objName)
    {
        clickCount++;
        logs.Add("Clicked: " + objName);
    }

    void OnApplicationQuit()
    {
        string path = Application.dataPath + "/data.txt";

        using (StreamWriter writer = new StreamWriter(path))
        {
            writer.WriteLine("Clicks: " + clickCount);
            writer.WriteLine("Time: " + timeSpent);

            foreach (string log in logs)
            {
                writer.WriteLine(log);
            }
        }
    }
}