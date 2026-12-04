namespace oop_workshop.core;

public abstract class User
{
    public User()
    {
    }
    
    public string Name { get; private set; }
    public string Age { get; private set; }
    public string Ssn { get; private set; }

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