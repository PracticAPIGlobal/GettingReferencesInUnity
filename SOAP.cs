using UnityEngine;

[CreateAssetMenu(fileName = "SOAP", menuName = "Custom/SOAP")]
public class SOAP : ScriptableObject
{
    public MonoClassA A;
    public MonoClassB B;
    public MonoClassC C;
}

public class MonoClassA : MonoBehaviour { }
public class MonoClassB : MonoBehaviour { }
public class MonoClassC : MonoBehaviour { }