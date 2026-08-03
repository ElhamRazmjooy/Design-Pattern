public interface IMediator
{
    void Notify(object sender, string ev);
}
public class LoginButton
{
    public void Enable() => Console.WriteLine("Login Button Is Enabled.");
    public void Disable() => Console.WriteLine("Login Button Is Disabled.");
}
public class UsernameTextBox
{
    private readonly IMediator _mediator;
    public string Text { get; private set; } = "";
    public UsernameTextBox(IMediator mediator) => _mediator = mediator;
    public void EnterText(string text)
    {
        Text = text;
        Console.WriteLine($"UserName: {text}");
        _mediator.Notify(this, "UsernameChanged");
    }
}
public class PasswordTextBox
{
    private readonly IMediator _mediator;
    public string Text { get; private set; } = "";
    public PasswordTextBox(IMediator mediator) => _mediator = mediator;
    public void EnterText(string text)
    {
        Text = text;
        Console.WriteLine($"Password: {text}");
        _mediator.Notify(this, "PasswordChanged");
    }
}
public class RememberMeCheckBox
{
    private readonly IMediator _mediator;
    public bool IsChecked { get; private set; }
    public RememberMeCheckBox(IMediator mediator) => _mediator=mediator;
    public void Check()
    {
        IsChecked = true;
        Console.WriteLine("Remember Me Checked");
        _mediator.Notify(this, "RememberMeChanged");
    }
    public void UnCheck()
    {
        IsChecked = false;
        Console.WriteLine("Remember Me Unchecked");
        _mediator.Notify(this, "RememberMeChanged");
    }
}
public class LoginMediator : IMediator
{
    public UsernameTextBox Username { get; set; }
    public PasswordTextBox Password { get; set; }
    public RememberMeCheckBox RememberMe { get; set; }
    public LoginButton Button { get; set; }
    public void Notify(object sender, string ev)
    {
        if (ev == "UsernameChanged" || ev == "PasswordChanged")
        {
            if (!string.IsNullOrWhiteSpace(Username.Text) && !string.IsNullOrWhiteSpace(Password.Text)) Button.Enable();
            else Button.Disable();
        }
        if (ev == "RememberMeChanged")
        {
            if (RememberMe.IsChecked) Console.WriteLine("Credentials will be remembered.");
            else Console.WriteLine("Credentials will NOT be remembered.");
        }
    }
}