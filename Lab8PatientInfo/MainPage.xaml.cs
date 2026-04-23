using System.Collections.ObjectModel;

namespace Lab8PatientInfo
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        App thisApp = Microsoft.Maui.Controls.Application.Current as App;
        private MySQLiteDatabase myDB;

        public MainPage()
        {
            InitializeComponent();
            this.cbxBMI.Items.Add("Underweight");
            this.cbxBMI.Items.Add("Normal");
            this.cbxBMI.Items.Add("Overweight");

            thisApp.PatientList = new ObservableCollection<Patient>();
            myDB = new MySQLiteDatabase();
        }

        private async void btnSubmit_Clicked(object sender, EventArgs e)
        {
            var response = await DisplayAlert("Confirmation", "Do you want to submit?", "OK", "Cancel");
            if (response)
            {
                Patient p = new Patient(count++, this.txtName.Text,
                    this.dtpDateOfBirth.Date, this.swtGender.IsToggled,
                    this.cbxIncome.SelectedItem.ToString(),
                    this.cbxBMI.SelectedItem.ToString());

                thisApp.PatientList.Add(p);
                myDB.insertPatient(p);
                await DisplayAlert("Information", "Information submitted", "OK");
            }
        }

        private void btnView_Clicked(object sender, EventArgs e)
        {
            Navigation.PushModalAsync(new PatientList(), true);
        }

        private void btnLoad_Patient_Clicked(object sender, EventArgs e) {
            thisApp.PatientList = myDB.loadPatient();
        }
    }
}
