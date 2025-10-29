    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;

    namespace MillionRealEstate.Models
    {
        public class PropertyImage
        {
            [BsonId]
            [BsonRepresentation(BsonType.ObjectId)]
            public string? IdPropertyImage { get; set; }

            [BsonRepresentation(BsonType.ObjectId)]
            public string? IdProperty { get; set; } // No obligatorio

            public string File { get; set; } = null!; // Ruta o nombre del archivo
            public bool Enabled { get; set; } = true; // Estado activo/inactivo
        }
    }
