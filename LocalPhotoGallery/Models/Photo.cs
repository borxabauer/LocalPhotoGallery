using SQLite;

namespace LocalPhotoGallery.Models
{
    public class Photo
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int AlbumId { get; set; } // Relaciona la foto con un álbum específico

        public string OriginalPath { get; set; } // Ruta en el disco duro (Ej: C:/Fotos/viaje.jpg)

        public string ThumbnailPath { get; set; } // Ruta de la miniatura optimizada que crearemos

        public string Title { get; set; }

        public DateTime DateTaken { get; set; } // Fecha en que se tomó la foto (metadatos)

        public DateTime AddedAt { get; set; } = DateTime.Now; // Fecha en que se subió a la app
    }
}