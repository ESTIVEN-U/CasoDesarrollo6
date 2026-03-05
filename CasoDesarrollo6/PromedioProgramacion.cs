using System;

namespace CasoDesarrollo6
{
    public class PromedioProgramacion
    {
        
        public string estudiante { get; set; }
        public int evaluacion1 { get; set; }
        public int evaluacion2 { get; set; }
        public int evaluacion3 { get; set; }
        public int actitudinal { get; set; }

        
        public double calculaPromedio()
        {
            return evaluacion1 * 0.15 +
                   evaluacion2 * 0.30 +
                   evaluacion3 * 0.50 +
                   actitudinal * 0.05;
        }

       
        public string determinaCondicion()
        {
            if (calculaPromedio() >= 10.5)
                return "Aprobado";
            else
                return "Desaprobado";
        }
    }
}