namespace Lab8PatientInfo;

public partial class PatientDetails : ContentPage
{
    App thisApp = Microsoft.Maui.Controls.Application.Current as App;

    public PatientDetails()
    {
        InitializeComponent();
    }

    public PatientDetails(Patient patient)
    {
        InitializeComponent();
        gridPatient.BindingContext = patient;
    }
}