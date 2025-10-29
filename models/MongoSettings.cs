namespace MillionRealEstate.Models
{
    public class MongoSettings
    {
        // Conexión y base de datos
        public string ConnectionString { get; set; } = null!;
        public string DatabaseName { get; set; } = null!;

        // Nombres de colecciones usados en el proyecto
        public string OwnerCollection { get; set; } = "Owners";
        public string PropertyCollection { get; set; } = "Properties";
        public string PropertyImageCollection { get; set; } = "PropertyImages";
        public string PropertyTraceCollection { get; set; } = "PropertyTraces";
    }
}
