namespace APBD_CW2_s25842.User_classes;

public class SystemUser
{
    private static int _idCounter;
    public int Id;
    public static List<SystemUser> Users = new List<SystemUser>();
    public int HowManyBorrowed { get; set; }
    
    public string Name;
    public string Surname;
    Type TypeOfUser;

    public SystemUser(string Name, string Surname)
    {
        Id = ++_idCounter;
        this.Name = Name;
        this.Surname = Surname;
        TypeOfUser = this.GetType();
        addSystemUser(this);
    }

    public static void addSystemUser(SystemUser systemUser)
    {
        Users.Add(systemUser);
    }
}