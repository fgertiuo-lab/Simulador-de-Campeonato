using System.Linq;

namespace MauiApp2.Pages;

public partial class TournamentPage : ContentPage
{
    private readonly List<string> _teams;
    private readonly List<MatchEntry> _matches = new();
    public TournamentPage(List<string> teams)
	{
		InitializeComponent();
        _teams = teams;
        BuildMatches();


    }
   
    private void BuildMatches()
    {
        {
            for (int i = 0; i < _teams.Count; i++)
            {
                for (int j = i + 1; j < _teams.Count; j++)
                {
                    string homeTeam = _teams[i];
                    string awayTeam = _teams[j];

                    
                    var matchLabel = new Label
                    {
                        Text = $"{homeTeam} vs {awayTeam}",
                        VerticalOptions = LayoutOptions.Center
                    };

                    var homeEntry = new Entry
                    {
                        Keyboard = Keyboard.Numeric,
                        WidthRequest = 55,
                        HorizontalTextAlignment = TextAlignment.Center
                    };

                    var awayEntry = new Entry
                    {
                        Keyboard = Keyboard.Numeric,
                        WidthRequest = 55,
                        HorizontalTextAlignment = TextAlignment.Center
                    };

                   
                    var row = new HorizontalStackLayout
                    {
                        Spacing = 10,
                        VerticalOptions = LayoutOptions.Center
                    };
                    row.Children.Add(matchLabel);
                    row.Children.Add(homeEntry);
                    row.Children.Add(awayEntry);

                    MatchesContainer.Children.Add(row);

                  
                    var matchEntry = new MatchEntry
                    {
                        HomeTeam = homeTeam,
                        AwayTeam = awayTeam,
                        HomeScoreEntry = homeEntry,
                        AwayScoreEntry = awayEntry
                    };

                    _matches.Add(matchEntry);
                }
            }
        }
    }
    private async void OnUpdateStandingsClicked(object? sender, EventArgs e)
    {
       

        var standingsByTeam = new Dictionary<string, TeamStanding>();

        foreach (var team in _teams)
        {
            
            standingsByTeam[team] = new TeamStanding
            {
                TeamName = team
            };
        }
        foreach (var match in _matches)
        {
            int.TryParse(match.HomeScoreEntry.Text, out int homeGoals);
            int.TryParse(match.AwayScoreEntry.Text, out int awayGoals);
            var homeStanding = standingsByTeam[match.HomeTeam];
            var awayStanding = standingsByTeam[match.AwayTeam];
            homeStanding.GoalsFor += homeGoals;
            homeStanding.GoalsAgainst += awayGoals;
            awayStanding.GoalsFor += awayGoals;
            awayStanding.GoalsAgainst += homeGoals;

            if (homeGoals > awayGoals)
            {
                homeStanding.Points += 3;
                homeStanding.Wins += 1;
                awayStanding.Losses += 1;

            }
            else if (awayGoals > homeGoals)
            {
                awayStanding.Points += 3;
                awayStanding.Wins += 1;
                homeStanding.Losses += 1;
            }
            else
            {
                homeStanding.Points += 1;
                awayStanding.Points += 1;
                homeStanding.Draws += 1;
                awayStanding.Draws += 1;
            }
        }

        var orderedStandings = standingsByTeam.Values
    .OrderByDescending(s => s.Points)
    .ThenByDescending(s => s.GoalDifference)
    .ThenByDescending(s => s.GoalsFor)
    .ToList();

        StandingsContainer.Children.Clear();

        for (int i = 0; i < orderedStandings.Count; i++)
        {
            var s = orderedStandings[i];
            var rowLabel = new Label
            {
                Text = $"{i + 1}º {s.TeamName} | Pts: {s.Points} | V: {s.Wins} E: {s.Draws} D: {s.Losses} | SG: {s.GoalDifference}"
            };

            StandingsContainer.Children.Add(rowLabel);
        }
    }
} 

  
public class MatchEntry
{
    public string HomeTeam { get; set; } = string.Empty;
    public string AwayTeam { get; set; } = string.Empty;

    public Entry HomeScoreEntry { get; set; } = new();

    public Entry AwayScoreEntry { get; set; } = new();
}
        

public class TeamStanding
{
    public string TeamName { get; set; } = string.Empty;

    public int Points { get; set; }

    public int Wins { get; set; }

    public int Draws { get; set; }

    public int Losses { get; set; }

    public int GoalsFor { get; set; }

    public int GoalsAgainst { get; set; }

    public int GoalDifference => GoalsFor - GoalsAgainst;


}