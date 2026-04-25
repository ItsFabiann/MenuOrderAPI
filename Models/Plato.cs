namespace MenuOrderAPI.Models
{
    public class Plato
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public string Imagen { get; set; } = string.Empty;
        public bool Disponible { get; set; } = true;
    }
}