using APBD_CW2_s25842.Hardware_classes;
using APBD_CW2_s25842.User_classes;

namespace APBD_CW2_s25842.Borrow;

public class Borrow
{
    
    public SystemUser whoBorrowed;
    public Hardware whatBorrowed;
    public Double howLongInDays;
    public Boolean? didReturnTheItemInTime;
    public static List<Borrow> borrowList= new List<Borrow>();

    public Borrow(SystemUser whoBorrowed, Hardware whatBorrowed, Double howLongInDays, Boolean didReturnTheItemInTime)
    {
        if (whoBorrowed.HowManyBorrowed <= 2 && whatBorrowed.IsAvaiable) /* uzaleznic od typu uzytkownika*/
        {
            this.whoBorrowed = whoBorrowed;
            this.whatBorrowed = whatBorrowed;
            this.howLongInDays = howLongInDays;
            this.didReturnTheItemInTime = didReturnTheItemInTime;
            whoBorrowed.HowManyBorrowed++;
            whatBorrowed.IsAvaiable = false;
            BorrowToSomeone(this);
            
        }

    }

    public static void BorrowToSomeone(Borrow borrow)
    {
        borrowList.Add(borrow);
    }
    
    

}