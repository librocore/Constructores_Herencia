namespace POO.Models
{
    public class Caja
    {
        public double Alto { get; set; }
        public double Ancho { get; set; }
        public double Profundidad { get; set; }
        
        // Constructor sin parámetros
        public Caja() { }

        // Constructor con parámetros
        public Caja(double alto, double ancho, double profundidad)
        {
            Alto = alto;
            Ancho = ancho;
            Profundidad = profundidad;
        }
        public double Volumen()
        {
            return Alto * Ancho * Profundidad;
        }
    }
}
