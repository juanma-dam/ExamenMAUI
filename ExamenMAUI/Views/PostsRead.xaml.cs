using ExamenMAUI.ViewModels;

namespace ExamenMAUI.Views;

public partial class PostsRead : ContentPage
{
	public PostsRead(ViewModelPost viewModelPost)
	{
		InitializeComponent();
		BindingContext = viewModelPost;
	}
}