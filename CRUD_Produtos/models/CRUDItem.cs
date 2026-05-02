namespace CRUDApi.Models
{
    public class CRUDItem
    {
        public long Id { get; set; }
        public string? Nome { get; set; }
        public string? Descricao { get; set; }
        public float Preco { get; set; }
        public bool Disponivel { get; set; }
        public float Custo { get; set; }
    }
}