using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArtificialssDemo.Models;
using ArtificialssDemo.Services;

namespace ArtificialssDemo.ViewModels;

/// <summary>"Request a Proposal": pick services, describe the project, validate, and submit (mock).</summary>
public partial class QuoteRequestViewModel(IProjectBriefService brief, INavigationService nav) : BaseViewModel
{
    static readonly Regex EmailPattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    /// <summary>"Services Requested" options from the site's proposal form.</summary>
    public ObservableCollection<SelectableService> Services { get; } =
    [
        new("MVP Development & Prototyping"),
        new("App Migration & Modernization"),
        new("Maintenance & Hosting"),
        new("Prototype → Production"),
    ];

    /// <summary>Items added from detail pages (the project brief).</summary>
    public ObservableCollection<Offering> BriefItems { get; } = [];

    /// <summary>Budget ranges exactly as offered on the site's form.</summary>
    public IReadOnlyList<string> BudgetOptions { get; } = ["< $10,000", "$10,000 - $50,000", "$50,000 - $100,000", "> $100,000"];

    [ObservableProperty] private string _companyName = string.Empty;
    [ObservableProperty] private string _companyWebsite = string.Empty;
    [ObservableProperty] private string _contactName = string.Empty;
    [ObservableProperty] private string _contactEmail = string.Empty;
    [ObservableProperty] private string _projectName = string.Empty;
    [ObservableProperty] private string _projectDescription = string.Empty;
    [ObservableProperty] private int _budgetIndex = -1;
    [ObservableProperty] private string _timeline = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasErrors))]
    private string _errors = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasBrief), nameof(IsBriefEmpty), nameof(BriefHeader))]
    private int _briefCount;

    public bool HasErrors => Errors.Length > 0;
    public bool HasBrief => BriefCount > 0;
    public bool IsBriefEmpty => BriefCount == 0;
    public string BriefHeader => $"Your project brief ({BriefCount})";

    [RelayCommand]
    void Appearing() => RefreshBrief();

    void RefreshBrief()
    {
        BriefItems.Clear();
        foreach (var o in brief.Items) BriefItems.Add(o);
        BriefCount = BriefItems.Count;
    }

    [RelayCommand]
    void RemoveFromBrief(Offering o)
    {
        brief.Remove(o.Id);
        RefreshBrief();
    }

    [RelayCommand]
    Task BrowseAsync() => nav.GoToAsync(Routes.Search);

    /// <summary>Validation rules; returns one message per problem (empty when valid).</summary>
    public IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(ContactName)) errors.Add("Contact name is required.");
        if (string.IsNullOrWhiteSpace(ContactEmail)) errors.Add("Contact email is required.");
        else if (!EmailPattern.IsMatch(ContactEmail.Trim())) errors.Add("Enter a valid email address.");
        if (string.IsNullOrWhiteSpace(ProjectName)) errors.Add("Project name is required.");
        if (ProjectDescription.Trim().Length < 20) errors.Add("Describe your project (at least 20 characters).");
        if (!Services.Any(s => s.IsSelected) && brief.Count == 0)
            errors.Add("Select at least one service, or add items to your project brief.");
        if (!string.IsNullOrWhiteSpace(CompanyWebsite) &&
            !Uri.TryCreate(WithScheme(CompanyWebsite.Trim()), UriKind.Absolute, out _))
            errors.Add("Company website doesn't look like a valid URL.");
        return errors;
    }

    static string WithScheme(string url) => url.Contains("://") ? url : $"https://{url}";

    [RelayCommand]
    async Task SubmitAsync()
    {
        var errors = Validate();
        Errors = string.Join("\n", errors.Select(e => $"• {e}"));
        if (errors.Count > 0) return;

        await RunBusyAsync(() => Task.Delay(800)); // mock network call — nothing leaves the device
        var picked = Services.Where(s => s.IsSelected).Select(s => s.Name).Concat(brief.Items.Select(o => o.Name)).ToList();
        await nav.AlertAsync("Proposal Received",
            $"We'll review your project and send a formal proposal within 2 business days.\n\n" +
            $"{ProjectName.Trim()} · {picked.Count} item(s)\n(Demo — nothing was sent.)");

        brief.Clear();
        RefreshBrief();
        foreach (var s in Services) s.IsSelected = false;
        CompanyName = CompanyWebsite = ContactName = ContactEmail = ProjectName = ProjectDescription = Timeline = string.Empty;
        BudgetIndex = -1;
    }
}
