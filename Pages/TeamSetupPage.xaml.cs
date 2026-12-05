namespace MauiApp2.Pages;

public partial class TeamSetupPage : ContentPage
{
    public TeamSetupPage()
    {
        InitializeComponent();
    }

    private async void OnGenerateTournamentClicked(object sender, EventArgs e)
    {
        string team1 = (Team1Entry.Text ?? string.Empty).Trim();
        string team2 = (Team2Entry.Text ?? string.Empty).Trim();
        string team3 = (Team3Entry.Text ?? string.Empty).Trim();
        string team4 = (Team4Entry.Text ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(team1) || string.IsNullOrWhiteSpace(team2) || string.IsNullOrWhiteSpace(team3) || string.IsNullOrWhiteSpace(team4))
        {
            ErrorLabel.Text = "Please enter all 4 team names.";
            ErrorLabel.IsVisible = true;
            return;
        }

        var teams = new List<string> { team1, team2, team3, team4 };

        if (teams.Distinct(StringComparer.OrdinalIgnoreCase).Count() != teams.Count)
        {
            ErrorLabel.Text = "Team names must be unique.";
            ErrorLabel.IsVisible = true;
            return;
        }
        ErrorLabel.IsVisible = false;
        ErrorLabel.Text = string.Empty;
        await Navigation.PushAsync(new TournamentPage(teams));
    } 
}

       