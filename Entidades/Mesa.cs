using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Restaurante.Entidades
{
    public class Mesa
    {
        public int Id { get; set; }
        public int Numero { get; set; }
        public int Capacidad { get; set; }


        [JsonIgnore]
        public List<Pedido> Pedidos { get; set; } = [];

    }
}

