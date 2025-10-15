using System;
using System.ComponentModel.DataAnnotations;

namespace GestionPrestamos.Api.Models
{
    public class Prestamos
    {
        [Key]
        public int PrestamoId { get; set; }

        public string NombreCliente { get; set; }

        public string Concepto { get; set; }

        public DateTime Fecha { get; set; }

        public double Balance { get; set; }
    }
}