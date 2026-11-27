public abstract class Notification
{
    protected string recipient_ { get; set; }

    public Notification(string recipient)
    {
        recipient_ = recipient;
    }
    public void Send()
    { 
       Console.Write($"Preparing to send to {recipient_}");
        actualsend();
    }
    public abstract void actualsend();
}


public class EmailNotification : Notification
{
    public string Subject { get; set; }
    public EmailNotification(string _Email, string _Subject) : base(_Email)
    {
        Subject = _Subject;
    }
    public override void actualsend()
    {
        Console.Write($"actually sent   to {recipient_} with subject {Subject}");
    }
}
public class SMSNotification : Notification
{

    public SMSNotification(string Number) : base(Number)
    {
        
    }
    public override void actualsend()
    {
        Console.Write($"actually sent  to {recipient_}");
    }
}


public class MainMethod
{
    public static void Main()
    {
        List<Notification> re = new List<Notification> {
                 new SMSNotification("1234"),
                 new EmailNotification("abc@gmail.com", "Welcome"),
                 new SMSNotification("9876543211"),
                 new EmailNotification("xyz@gmail.com", "Order Confirmation"),
                 new SMSNotification("9876543212")
            };
        foreach(Notification r in re) 
        {
            r.Send();
        }
    }
}