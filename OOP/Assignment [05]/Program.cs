using static System.Runtime.InteropServices.JavaScript.JSType;
class program
{
    static void Main(string[] args)
    {
        IShape circle=new Circle(7.5);
        IShape rectangle = new Rectangle(4, 5);
        circle.DisplayShapeInfo();
        rectangle.DisplayShapeInfo();


        IAuthenticationService authenticationService = new BasicAuthenticationService();
        bool authenticated = authenticationService.AuthenticateUser("admin", "1010");
        bool authorized = authenticationService.AuthorizeUser("admin", "Admin");
        Console.WriteLine($"Authenticated: {authenticated}");
        Console.WriteLine($"Authorized: {authorized}");



        INotificationService emailService=new EmailNotificationService();
        INotificationService smsService = new SmsNotificationService();
        INotificationService pushService=new PushNotificationService();
        emailService.SendNotification("user@example.com", "Welcome!");
        smsService.SendNotification("0123456789", "Your code is 1234");
        pushService.SendNotification("user12", "You have a new message ");
    }
}
#region Question 01:
//Define an interface named IShape with a property Area and a method DisplayShapeInfo. Create two interfaces, 
//    ICircle and IRectangle, that inherit from IShape. Implement these interfaces in classes Circle and Rectangle. 
//    Test your implementation by creating instances of both classes and displaying their shape information.
 interface IShape
{
    double Area { get; }
    public void DisplayShapeInfo();
}
interface ICircle : IShape
{
    public double Radius {  get; }
}
interface IRectangle : IShape
{
    public double Width { get; }
     public double Height { get; }
}
class Circle : ICircle
{
  public  double Radius { get; }
    public Circle(double radius)
    {
        Radius = radius;
    }
    public double Area => Math.PI * Radius * Radius;
    public void DisplayShapeInfo()
    {
        Console.WriteLine($"Circle - Radius: {Radius}, Area: {Area:F2}");
    }
}
class Rectangle : IRectangle
{
   public double Width { get; }
    public double Height { get; }
    public Rectangle(double width , double height) 
    {
        Width = width;
        Height = height;
    }
    public double Area=>Width*Height;
    public void DisplayShapeInfo()
    {
        Console.WriteLine($"Rectangle - Width: {Width}, Height: {Height}, Area: {Area}");
    }
}


#endregion

#region Question 02:
//In this example,
//1-We start by defining the IAuthenticationService interface with two methods: AuthenticateUser and AuthorizeUser.
//The BasicAuthenticationService class implements this interface and provides the specific implementation for these methods.
//2-In the BasicAuthenticationService class, the AuthenticateUser method compares the provided username and password 
//with the stored credentials. It returns true if the user is authenticated and false otherwise. The AuthorizeUser 
//method checks if the user with the given username has the specified role. 
//It returns true if the user is authorized and false otherwise.
//3-In the Main method, we create an instance of the BasicAuthenticationService class and assign it to the authService variable of type IAuthenticationService. We then call the AuthenticateUser and AuthorizeUser methods
//using this interface reference..This implementation allows you to switch the authentication service implementation
//easily by creating a new class that implements the IAuthenticationService interface and providing the desired
//logic for authentication and authorization.

interface IAuthenticationService
{
    bool AuthenticateUser(string UserName , string Password);
    bool AuthorizeUser(string UserName, string Role);
}
class BasicAuthenticationService : IAuthenticationService
{
  public  bool AuthenticateUser(string userName, string password)
    {
        return userName=="admin"&& password=="1010";
    }
  public  bool AuthorizeUser(string userName, string role)
    {
        return userName == "admin" && role == "Admin";
    }
}
#endregion


#region Question 03:
//1 - we define the INotificationService interface with a method SendNotification that takes a recipient and a message as parameters.
//2-We then create three classes: EmailNotificationService, SmsNotificationService, and PushNotificationService, 
// which implement the INotificationService interface.
//3 - In each implementation, we provide the logic to send notifications through the respective communication channel:
//4 - The EmailNotificationService class simulates sending an email by outputting a message to the console.
//5-The SmsNotificationService class simulates sending an SMS by outputting a message to the console.
//6-The PushNotificationService class simulates sending a push notification by outputting a message to the console.
//7-In the Main method, we create instances of each notification service class and call the SendNotification method with sample recipient and message values.
//This implementation allows you to easily switch between different notification channels by creating new classes that implement 
//    the INotificationService interface and provide the specific logic for each channel.
interface INotificationService
{
void SendNotification(string recipient,string message);

}
class EmailNotificationService : INotificationService
{
    public void SendNotification(string recipient, string message)
    {
        Console.WriteLine($"Email to {recipient}: {message}");
    }
}
class SmsNotificationService :INotificationService
{
    public void SendNotification(string recipient, string message)
    {
        Console.WriteLine($"SMS to {recipient}: {message}");
    }
}
class PushNotificationService:INotificationService
{
    public void SendNotification(string recipient, string message)
    {
        Console.WriteLine($"Push notification to {recipient}: {message}");
    }
}

#endregion