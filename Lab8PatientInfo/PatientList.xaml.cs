using Microsoft.Maui.Controls;

namespace Lab8PatientInfo;

public partial class PatientList : ContentPage
{
    App thisApp = Microsoft.Maui.Controls.Application.Current as App;
    public PatientList()
	{
		InitializeComponent();

        collectionView.ItemsSource = thisApp.PatientList;
    }

    private void btnView_Clicked(object sender, EventArgs e)
    {
        Navigation.PushModalAsync(new PatientList(), true);
    }

    private void collectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Patient selectedPatient = (Patient)collectionView.SelectedItem;
        Navigation.PushModalAsync(new PatientDetails(selectedPatient), true);
    }
}