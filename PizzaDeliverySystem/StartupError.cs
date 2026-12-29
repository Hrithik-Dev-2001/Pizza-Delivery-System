namespace PizzaDeliverySystem;

// Shows why the app could not start, instead of a blank "500.30" page.
public class StartupError
{
    // Encapsulation: the message can only be set when the object is created.
    private readonly string _message;

    public StartupError(Exception error)
    {
        _message = "The app could not set up the database.\n\n" + error.Message;
    }

    public Task Show(HttpContext context)
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "text/plain; charset=utf-8";
        return context.Response.WriteAsync(_message);
    }
}
