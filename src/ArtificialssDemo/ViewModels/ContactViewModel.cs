using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArtificialssDemo.Services;

namespace ArtificialssDemo.ViewModels;

/// <summary>Contact details from artificialss.ai plus a small mock profile.</summary>
public partial class ContactViewModel(INavigationService nav, IProjectBriefService brief) : BaseViewModel
{
    public const string Email = "info@artificialss.ai";
    public const string Website = "https://artificialss.ai";
    public const string LinkedIn = "https://www.linkedin.com/company/artificialss/";
    public const string XProfile = "https://x.com/ArtificialssAI";
    public const string GitHub = "https://github.com/Artificialss";

    public string EmailAddress => Email;
    public string Headquarters => "Turrialba, Costa Rica";
    public string Languages => "English & Spanish";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSignedOut))]
    private bool _isSignedIn;

    [ObservableProperty] private string _profileName = string.Empty;
    [ObservableProperty] private string _profileEmail = string.Empty;
    [ObservableProperty] private string _greeting = string.Empty;
    [ObservableProperty] private string _briefSummary = string.Empty;

    public bool IsSignedOut => !IsSignedIn;

    [RelayCommand]
    void Appearing() => BriefSummary = brief.Count switch
    {
        0 => "Your project brief is empty.",
        1 => "1 item in your project brief.",
        var n => $"{n} items in your project brief.",
    };

    [RelayCommand]
    async Task SaveProfileAsync()
    {
        if (string.IsNullOrWhiteSpace(ProfileName) || string.IsNullOrWhiteSpace(ProfileEmail) || !ProfileEmail.Contains('@'))
        {
            await nav.AlertAsync("Your profile", "Enter your name and a valid email (demo — stored in memory only).");
            return;
        }
        await RunBusyAsync(() => Task.Delay(400));
        Greeting = $"Hi, {ProfileName.Trim().Split(' ')[0]}";
        IsSignedIn = true;
    }

    [RelayCommand] void SignOut() { IsSignedIn = false; ProfileName = ProfileEmail = string.Empty; }

    [RelayCommand] Task EmailAsync() => nav.OpenUrlAsync($"mailto:{Email}");
    [RelayCommand] Task WebsiteAsync() => nav.OpenUrlAsync(Website);
    [RelayCommand] Task LinkedInAsync() => nav.OpenUrlAsync(LinkedIn);
    [RelayCommand] Task XAsync() => nav.OpenUrlAsync(XProfile);
    [RelayCommand] Task GitHubAsync() => nav.OpenUrlAsync(GitHub);
    [RelayCommand] Task QuoteAsync() => nav.GoToAsync(Routes.QuoteRequest);
    [RelayCommand] Task LegalCallAsync() => nav.GoToAsync(Routes.Category, Id("legal-calls"));
}
