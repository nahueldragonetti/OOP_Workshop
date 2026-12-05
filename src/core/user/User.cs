namespace oop_workshop.core;

public abstract class User
{
    public string Name { get; private set; }
    public int Age { get; private set; }
    public string Ssn { get; private set; }
    
    public User(string SSN, string name, int age)
    {
        this.Ssn = SSN;
        this.Name = name;
        this.Age = age;
    }

    public virtual void RoleAssignment()
    {
    }
    
    public virtual void Select()
    {
    }

    public virtual void Preview()
    {
    }

    public virtual void List()
    {
    }
    
}