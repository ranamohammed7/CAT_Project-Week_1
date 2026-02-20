public interface INotoficationChannel {
    Task sendAsync(string message);
}
public class EmailNotification : INotoficationChannel 
{ 
    public async Task sendAsync(string message)
    {
        await Task.Delay(3000);
        Console.ForegroundColor = ConsoleColor.DarkBlue;
        Console.WriteLine($"[Email] sent :{message}");
        Console.ResetColor();
    }
}
public class SmsNotification : INotoficationChannel
{
    public async Task sendAsync(string message)
    {
        await Task.Delay(3000);
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine($"[SMS] sent :{message}");
        Console.ResetColor();

    }
}
public class PushNotification : INotoficationChannel
{
    public async Task sendAsync(string message)
    {
        await Task.Delay(3000);
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine($"[Push] sent :{message}");
        Console.ResetColor();
    }
}
 public static class NotificationFactory
{
    public static INotoficationChannel createNotofication(string type)
    {
        switch (type.ToUpper())
        {
            case "EMAIL":
                return new EmailNotification();
            case "SMS":
                return new SmsNotification();
            case "PUSH":
                return new PushNotification();
            default:
                throw new Exception("Invalid Notification Type");
        }
    }
}
public class UserPreferences
{
    public List<string> EnabledChannels { get; set; } = new List<string>();
}
 public class NotificationManager
{
    private readonly UserPreferences preferences;

    public NotificationManager(UserPreferences preferences)
    {
        this.preferences = preferences;
    }

    public async Task NotifyAsync(string message)
    {
        foreach (var channelType in this.preferences.EnabledChannels)
        {
            var channel = NotificationFactory.createNotofication(channelType);
            await channel.sendAsync(message);
        }
    }
}
public class NotificationService
{
    public event Func<string, Task> notifPlaced;

    public async Task PlaceOrder(string orderDetails)
    {
        Console.WriteLine($"Order Placed: {orderDetails}");

        if (notifPlaced != null)
            await notifPlaced.Invoke(orderDetails);
    }
}
class Program
{
    static async Task Main(string[] args)
    {
        var preferences = new UserPreferences();
        preferences.EnabledChannels.Add("email");
        preferences.EnabledChannels.Add("SMS");
        var manager = new NotificationManager(preferences);
        var orderService = new NotificationService();
        orderService.notifPlaced += async (details) =>
        {
            await manager.NotifyAsync($"New Order: {details}");
        };
        Console.ForegroundColor = ConsoleColor.DarkMagenta;
        await orderService.PlaceOrder("Order #1234");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.DarkMagenta;
        await orderService.PlaceOrder("Order #5678");
        Console.ResetColor();
        await Task.Delay(3000);
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("All Notifications Sent Successfully!");
        Console.ResetColor();
    }
}


