function setTheme(theme) {
    document.documentElement.setAttribute('data-theme', theme);
    var label = document.getElementById('theme-label');

    if (label) label.textContent = theme === 'dark' ? 'Light Mode' : 'Dark Mode';
    function setTheme(theme) {
        document.documentElement.setAttribute('data-theme', theme);
        var label = document.getElementById('theme-label');

        if (label) label.textContent = theme === 'dark' ? 'Light Mode' : 'Dark Mode';
    }
}