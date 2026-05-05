namespace DateHandling;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void btnCalculateDays_Click(object sender, EventArgs e)
    {
        // Get today's date.
        DateTime currentDate = DateTime.Today;

        // Get the future date too.
        DateTime futureDate = DateTime.Parse(txtFutureDate.Text);

        // Subtract the current date from the future date.
        TimeSpan dueDays = futureDate - currentDate;

        // Get the number of full days from the TimeSpan.
        int daysUntilDue = dueDays.Days;

        // Message builder deluxe.
        string message =
            $"Current date:\t{currentDate:d}\n\n" +
            $"Future date:\t{futureDate:d}\n\n" +
            $"Days until due:\t{daysUntilDue}";

        MessageBox.Show(message, "Due Days Calculation");
    }

    private void btnCalculateAge_Click(object sender, EventArgs e)
    {
        // Get today's date.
        DateTime currentDate = DateTime.Today;

        // Happy Birthday
        DateTime birthDate = DateTime.Parse(txtBirthDate.Text);

        // Subtract the birth year from the current year.
        int age = currentDate.Year - birthDate.Year;

        // Not sure if mandatory, but added a checker to subtract 1 if they didn't have their birth date yet this year.
        if (birthDate.Date > currentDate.AddYears(-age))
        {
            age--;
        }

        // Message Builder Extreme
        string message =
            $"Current date:\t{currentDate:D}\n\n" +
            $"Birth date:\t{birthDate:D}\n\n" +
            $"Age:\t\t{age}";

        MessageBox.Show(message, "Age Calculation");
    }

    private void btnExit_Click(object sender, EventArgs e)
    {

        this.Close();
    }
}