namespace MenuOrderAPI.DTOs
{
    public class CrearPedidoDto
    {
        public string EmailCliente { get; set; } = string.Empty;
        public string NombreCliente { get; set; } = string.Empty;
        public string Mesa { get; set; } = string.Empty;
        public string MetodoPago { get; set; } = string.Empty;
        public List<ItemPedidoDto> Items { get; set; } = new();
    }

    public class ItemPedidoDto
    {
        public string NombrePlato { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
    }
}