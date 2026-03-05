using NewsApp.Models;

namespace NewsApp.Pages;

public partial class NewsDetailPage : ContentPage
{
    private readonly Article _article;

    public NewsDetailPage(Article article)
    {
        InitializeComponent();
        _article = article;
        BindingContext = new ArticleDetailVm(article);
    }

    private async void OnOpenSourceClicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_article?.Url))
                return;

            await Launcher.Default.OpenAsync(_article.Url);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private sealed class ArticleDetailVm
    {
        public ArticleDetailVm(Article article)
        {
            Title = article?.Title ?? "";
            Image = article?.Image ?? "";

            // GNews content can be null or truncated. Fall back gracefully.
            var content = article?.Content;
            if (string.IsNullOrWhiteSpace(content))
                content = article?.Description;

            ContentDisplay = string.IsNullOrWhiteSpace(content)
                ? "(No content available for this article.)"
                : content;
        }

        public string Title { get; }
        public string Image { get; }
        public string ContentDisplay { get; }
    }
}
