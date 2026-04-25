namespace MenuOrderAPI.Models
{
    public class ItemPedido
    {
        public int Id { get; set; }
        public string PedidoId { get; set; } = string.Empty;
        public string NombrePlato { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Cantidad { get; set; } = 1;
        public Pedido? Pedido { get; set; }
    }
}