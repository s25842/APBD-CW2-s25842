namespace APBD_CW2_s25842.Hardware_classes;

public class Projector : Hardware
{
    public string _prjectorName;
    public string _company;

    Projector(string name, Double priceToRent, string projectorName,  string company) : base(name, priceToRent)
    {
        this._prjectorName = projectorName;
        this._company = company;
    }

}