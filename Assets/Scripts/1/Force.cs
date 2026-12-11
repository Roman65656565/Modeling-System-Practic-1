using NUnit.Framework.Constraints;
using UnityEngine;

[System.Serializable]
public class Force
{
    public Vector3 Vector;
    public Color color;
    public string Name;

    public Force(Vector3 v, Color c, string n)
    {
        Vector = v;
        color = c;
        Name = n;
    }
}
