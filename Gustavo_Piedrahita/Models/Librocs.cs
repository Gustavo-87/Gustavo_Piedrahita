namespace GustavoPiedrahita.Models
{
    public class Libro
    {
        public int Id { get; set; }
        public int LibreriaId { get; set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public string Genero { get; set; }

        public Libreria? Libreria { get; set; }
    }
}