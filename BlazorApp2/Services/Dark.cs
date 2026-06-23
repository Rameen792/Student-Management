namespace BlazorApp2.Services;

public class Dark
{
    private string _theme = "light";

    public string CurrentTheme => _theme;

    public event Action? ThemeChanged;

    public void SetTheme(string theme)
    {
        if (theme != "light" && theme != "dark")
            theme = "light";

        if (_theme != theme)
        {
            _theme = theme;
            ThemeChanged?.Invoke();
        }
    }

    public void ToggleTheme()
    {
        SetTheme(_theme == "light" ? "dark" : "light");
    }
}
