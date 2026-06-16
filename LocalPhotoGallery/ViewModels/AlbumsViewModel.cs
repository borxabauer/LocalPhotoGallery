using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LocalPhotoGallery.Models;
using LocalPhotoGallery.Services;

namespace LocalPhotoGallery.ViewModels
{
    // Usamos "partial" porque el CommunityToolkit autogenerará código aburrido por nosotros por detrás
    public partial class AlbumsViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        // Esta lista notificará automáticamente a la interfaz gráfica cuando se añada o quite un álbum
        public ObservableCollection<Album> Albums { get; } = new ObservableCollection<Album>();

        // Propiedad para el campo de texto donde el usuario escribe el nombre del nuevo álbum
        [ObservableProperty]
        private string _newAlbumName;

        // El constructor recibe el servicio de la base de datos
        public AlbumsViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        // Método para cargar los álbumes desde la base de datos local
        [RelayCommand]
        public async Task LoadAlbumsAsync()
        {
            var albumsFromDb = await _databaseService.GetAlbumsAsync();

            Albums.Clear();
            foreach (var album in albumsFromDb)
            {
                Albums.Add(album);
            }
        }

        // Método para crear un álbum nuevo al pulsar un botón
        [RelayCommand]
        public async Task CreateAlbumAsync()
        {
            // Si el usuario no ha escrito nada o solo espacios, no hacemos nada
            if (string.IsNullOrWhiteSpace(NewAlbumName))
                return;

            var nuevoAlbum = new Album
            {
                Name = NewAlbumName.Trim()
            };

            // Lo guardamos en SQLite
            await _databaseService.SaveAlbumAsync(nuevoAlbum);

            // Limpiamos el campo de texto de la pantalla
            NewAlbumName = string.Empty;

            // Recargamos la lista para que aparezca de inmediato el nuevo álbum
            await LoadAlbumsAsync();
        }
    }
}