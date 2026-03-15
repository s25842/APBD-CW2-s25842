namespace APBD_CW2_s25842.Hardware_classes;

public class Laptop :Hardware
{
     int _width;
     int _height;
     public string _company;
     
     Laptop(string name, Double priceToRent, int width, int height, string prjectorName, string company) : base(name, priceToRent)
     {
          this._width = width;
          this._height = height;
          this._company = company;
     }
}