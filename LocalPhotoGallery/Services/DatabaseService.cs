using SQLite;
using LocalPhotoGallery.Models;

namespace LocalPhotoGallery.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        // Este método inicializa la base de datos de forma segura
        private async Task InitAsync()
        {
            if (_database != null)
                return;

            // Definimos la ruta local donde se guardará el archivo .db3 en tu PC
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "PhotoGallery.db3");

            // Creamos la conexión asíncrona (para no congelar la pantalla al leer/escribir)
            _database = new SQLiteAsyncConnection(dbPath);

            // Creamos las tablas basándonos en los modelos que hicimos en el paso anterior
            await _database.CreateTableAsync<Album>();
            await _database.CreateTableAsync<Photo>();
        }

        #region MÉTODOS PARA ÁLBUMES

        // Obtener todos los álbumes creados
        public async Task<List<Album>> GetAlbumsAsync()
        {
            await InitAsync();
            return await _database.Table<Album>().ToListAsync();
        }

        // Guardar un álbum nuevo o actualizar uno existente
        public async Task<int> SaveAlbumAsync(Album album)
        {
            await InitAsync();
            if (album.Id != 0)
            {
                return await _database.UpdateAsync(album);
            }
            else
            {
                return await _database.InsertAsync(album);
            }
        }

        // Eliminar un álbum
        public async Task<int> DeleteAlbumAsync(Album album)
        {
            await InitAsync();
            return await _database.DeleteAsync(album);
        }

        #endregion

        #region MÉTODOS PARA FOTOS

        // Obtener las fotos de un álbum específico
        public async Task<List<Photo>> GetPhotosByAlbumAsync(int albumId)
        {
            await InitAsync();
            return await _database.Table<Photo>()
                                  .Where(p => p.AlbumId == albumId)
                                  .ToListAsync();
        }

        // Guardar una foto en la base de datos
        public async Task<int> SavePhotoAsync(Photo photo)
        {
            await InitAsync();
            if (photo.Id != 0)
            {
                return await _database.UpdateAsync(photo);
            }
            else
            {
                return await _database.InsertAsync(photo);
            }
        }

        // Eliminar una foto de la base de datos
        public async Task<int> DeletePhotoAsync(Photo photo)
        {
            await InitAsync();
            return await _database.DeleteAsync(photo);
        }

        #endregion
    }
}