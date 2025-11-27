using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Task1;

public partial class UserControl1 : UserControl
{
    public UserControl1()
    {
        //InitializeComponent();
        AvaloniaXamlLoader.Load(this);
    }
}