using System;
using System.Collections.Generic;

namespace Restaurante.Entidades;

public class Pedido
{
    public int Id { get; set; }
    public int MesaId { get; set; }
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = "Pendiente";
    public int? UsuarioId { get; set; }       // NUEVO: mesero
    public string? Observacion { get; set; }  // NUEVO: "sin ají"

    public Mesa? Mesa { get; set; }
    public List<DetallePedido> Detalles { get; set; } = [];
}