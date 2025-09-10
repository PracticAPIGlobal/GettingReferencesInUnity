using UnityEngine;

public class SingletonMono : MonoBehaviour
{
    [field: SerializeField]
    public MonoClassA EnemiesSpawner { get; private set; }
    [field: SerializeField] 
    public MonoClassB MainMenuDataService { get; private set; }
    [field: SerializeField] 
    public MonoClassC CameraService { get; private set; }
    
    public static SingletonMono Instance { get; private set; }
    
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(this);
    }
}
