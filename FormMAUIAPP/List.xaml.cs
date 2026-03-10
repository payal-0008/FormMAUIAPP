using FormMAUIAPP.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;
namespace FormMAUIAPP;

public partial class List : ContentPage
{
    public ObservableCollection<ListModel> ListModel { get; set; }
  
    public List()
	{
		InitializeComponent();
		LoadData();
    
        BindingContext = this;
    }

    void LoadData()
    {
        ListModel = new ObservableCollection<ListModel> 
    {
        new ListModel { Name = "Apple",  Image="laptop.jpg"},
        new ListModel { Name = "OnePlus", Image="oneplus.jpg" },
        new ListModel { Name = "HeadPhone", Image="headphone.jpg"},
        new ListModel { Name = "EarBuds", Image="earbuds.jpg"},
        new ListModel{Name="Speaker", Image="speaker.jpg"}
    };
        
    }
    
    private async void ViewDetails_Clicked(object sender, EventArgs e)
    {
        Button btn = sender as Button;

        ListModel product = btn.BindingContext as ListModel;

        await Navigation.PushAsync(new DetailPage(product));
    }
}