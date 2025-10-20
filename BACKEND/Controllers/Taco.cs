using System;
using System.ComponentModel.DataAnnotations;

namespace BACKEND.Controllers
{
    public class Taco
    {
        public Guid Id { get; } 

        public string Sabor { get; set; }
        public int NumeroDeTortillas { get; set; }
        public bool TieneQueso { get; set; }
        public DateTime FechaDeCreacion { get; } = DateTime.Now;

        public Taco()
        {
            Id = Guid.NewGuid(); 
        }
    }
}
