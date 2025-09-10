public class Singleton
{
    public static Singleton Instance { get; private set; } = new Singleton();
    public ClassA A { get; private set; }
    public ClassB B { get; private set; }
    public ClassC C { get; private set; }
    
    private Singleton()
    {
        A = new ClassA();
        B = new ClassB();
        C = new ClassC();
    }
}

public class ClassA{}
public class ClassB{}
public class ClassC{}