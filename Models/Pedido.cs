namespace MenuOrderAPI.Models
{
    public class Pedido
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string CodigoPedido { get; set; } = string.Empty;
        public string EmailCliente { get; set; } = string.Empty;
        public string NombreCliente { get; set; } = string.Empty;
        public string Mesa { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public string Estado { get; set; } = "Pendiente";
        public DateTime Fecha { get; set; } = DateTime.Now;
        public List<ItemPedido> Items { get; set; } = new();
    }
}