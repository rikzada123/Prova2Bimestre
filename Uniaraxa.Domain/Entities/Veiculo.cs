namespace Uniaraxa.Domain.Entities;
    public class Veiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Ano { get; set; }
        public decimal ValorDiaria { get; set; }
        public bool Disponivel { get; set; }
    }
