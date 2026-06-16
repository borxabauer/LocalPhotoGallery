using LocalPhotoGallery.ViewModels;

namespace LocalPhotoGallery
{
    public partial class MainPage : ContentPage
    {
        private readonly AlbumsViewModel _viewModel;

        public MainPage(AlbumsViewModel viewModel)
        {
            InitializeComponent();

            // Asignamos el ViewModel que configuramos en MauiProgram
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        // Este método se ejecuta automáticamente cada vez que la pantalla aparece en el monitor
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Llamamos al comando del ViewModel para cargar los álbumes desde la base de datos local
            await _viewModel.LoadAlbumsCommand.ExecuteAsync(null);
        }
    }
}