namespace APBD_CW2_s25842.Hardware_classes;

public class Camera : Hardware
{
    public int _Zoom;
    public int _Memory;
    public string _company;

    Camera(string name, Double priceToRent, int zoom, int memory, string company) : base(name, priceToRent)
    {
        _Zoom = zoom;
        _Memory = memory;
        _company = company;
        
    }
}