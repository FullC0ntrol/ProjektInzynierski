using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjektInzynierski.Models
{
    public class Turniej
    {
		[Key] 
		public int Id { get; set; }
		public string Nazwa { get; set; } = string.Empty;
        public string Dyscyplina { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public string Lokalizacja { get; set; } = string.Empty;
        public string Status { get; set; } = "Planowany";

        public List<Drużyna> Drużyny { get; set; } = new List<Drużyna>(); 
        public List<Mecz> Mecze { get; set; } = new List<Mecz>(); 
    }
}
