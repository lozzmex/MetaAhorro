using MetaAhorroMVVM.ViewModels;
namespace MetaAhorroMVVM.Views;
public partial class AhorroPage : ContentPage
{
    public AhorroPage()
    {
        InitializeComponent();
        BindingContext = new AhorroViewModel();
    }
}