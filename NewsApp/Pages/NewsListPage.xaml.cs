using NewsApp.Models;
using NewsApp.Services;
using System.Collections.ObjectModel;

namespace NewsApp.Pages;

public partial class NewsListPage : ContentPage
{
    private readonly string _categoryName;
    private readonly ObservableCollection<Article> _articles = new();

    public NewsListPage(string categoryName)
    {
        InitializeComponent();

        _categoryName = categoryName;
        Title = categoryName;

        CvArticles.ItemsSource = _articles;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadArticlesAsync();
    }

    private async Task LoadArticlesAsync()
    {
        try
        {
            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;

            _articles.Clear();

            var apiService = new ApiService();
            var newsResult = await apiService.GetNews(_categoryName);

            if (newsResult?.Articles is null)
                return;

            foreach (var article in newsResult.Articles)
                _articles.Add(article);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Could not load news.\n\n{ex.Message}", "OK");
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }

    private async void OnArticleSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = e.CurrentSelection?.FirstOrDefault() as Article;
        if (selected is null)
            return;

        // allow selecting the same article again later
        CvArticles.SelectedItem = null;

        await Navigation.PushAsync(new NewsDetailPage(selected));
    }
}
