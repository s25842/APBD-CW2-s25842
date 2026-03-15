namespace APBD_CW2_s25842.Hardware_classes;

public class Hardware
{
    private static int _idCounter;
    public int Id;
    public string Name {get; set;}
    public Boolean IsAvaiable;
    public Double PriceToRent;
    public static List<Hardware> HardwareList = new List<Hardware>();
    
    

    protected Hardware(string name, Double priceToRent)
    {
        Id = ++_idCounter;
        Name = name;
        IsAvaiable = true;
        PriceToRent = priceToRent;
        AddHardware(this);
    }

    public void AddHardware(Hardware hardware)
    {
        HardwareList.Add(hardware);
    }

    public void AllHardwareWithStatus()
    {
        foreach (Hardware hardware in HardwareList)
        {
            hardware.ToString();
        }
    }

    public void OnlyAvaiableHardware()
    {
        foreach (Hardware hardware in HardwareList)
        {
            if (hardware.IsAvaiable)
            {
                hardware.ToString();
            }
        }
    }

    public new void ToString()
    {
        Console.WriteLine("Id: "+Id+" Name: "+Name+" Is avaiable? : "+IsAvaiable + " PriceToRent: "+PriceToRent);
        
    }

    public void MakeHardwareNotAvaiable()
    {
        this.IsAvaiable = false;
    }

    public void MakeHardwareAvaiable()
    {
        this.IsAvaiable = true;
    }
}