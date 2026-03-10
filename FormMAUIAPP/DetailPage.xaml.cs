using FormMAUIAPP.Models;

namespace FormMAUIAPP;

public partial class DetailPage : ContentPage
{
    public DetailPage(ListModel model)
    {
        InitializeComponent();
        BindingContext = model;
    }
}