namespace CasoDesarrollo6
{
    public partial class frmProgramacion : Form
    {
        public frmProgramacion()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Objeto de la clase Promedio Programación
            PromedioProgramacion objP = new PromedioProgramacion();

            //Enviando los valores a la clase
            objP.estudiante = txtEstudiante.Text;
            objP.evaluacion1 = int.Parse(txtEva1.Text);
            objP.evaluacion2 = int.Parse(txtEva2.Text);
            objP.evaluacion3 = int.Parse(txtEva3.Text);
            objP.actitudinal = int.Parse(txtActitudinal.Text);

            //Calculando el promedio
            double promedio = objP.calculaPromedio();
            string condicion = objP.determinaCondicion();

            //Imprimir en la lista
            ListViewItem fila = new ListViewItem(objP.estudiante);
            fila.SubItems.Add(objP.evaluacion1.ToString("0.00"));
            fila.SubItems.Add(objP.evaluacion2.ToString("0.00"));
            fila.SubItems.Add(objP.evaluacion3.ToString("0.00"));
            fila.SubItems.Add(objP.actitudinal.ToString("0.00"));
            fila.SubItems.Add(objP.calculaPromedio().ToString("0.00"));
            fila.SubItems.Add(objP.determinaCondicion());
            lvEvaluaciones.Items.Add(fila);

            //Imprimir las estadísticas
            estadisticas();
        }
        //Método que determina la suma de todos los promedios
        double sumaPromedios()
        {
            double suma = 0;
            for (int i = 0; i < lvEvaluaciones.Items.Count; i++)
            {
                suma += double.Parse(lvEvaluaciones.Items[i].SubItems[5].Text);
            }
            return suma;
        }

        //Método que determina cual es el promedio mas alto
        double promedioMasAlto()
        {
            double mayor = 0;
            for (int i = 0; i < lvEvaluaciones.Items.Count; i++)
            {
                if (double.Parse(lvEvaluaciones.Items[i].SubItems[5].Text) > mayor)
                {
                    mayor = double.Parse(lvEvaluaciones.Items[i].SubItems[5].Text);
                }
            }
            return mayor;
        }
        //Método que determina cual es el promedio mas bajo
        double promedioMasBajo()
        {
            double menor = int.MaxValue;
            for (int i = 0; i < lvEvaluaciones.Items.Count; i++)
            {
                if (double.Parse(lvEvaluaciones.Items[i].SubItems[5].Text) < menor)
                {
                    menor = double.Parse(lvEvaluaciones.Items[i].SubItems[5].Text);
                }
            }
            return menor;
        }

        //Método que determina el total de aprobados
        int totalAprobados()
        {
            int cAprobados = 0;
            for (int i = 0; i < lvEvaluaciones.Items.Count; i++)
            {
                if (double.Parse(lvEvaluaciones.Items[i].SubItems[5].Text) > 10)
                {
                    cAprobados++;
                }
            }
            return cAprobados;
        }
        //Método que determina el total de desaprobados
        int totalDesaprobados()
        {
            int cDesaprobados = 0;
            for (int i = 0; i < lvEvaluaciones.Items.Count; i++)
            {
                if (double.Parse(lvEvaluaciones.Items[i].SubItems[5].Text) <= 10)
                {
                    cDesaprobados++;
                }
            }
            return cDesaprobados;
        }

        void estadisticas()
        {
            lstR.Items.Clear();
            lstR.Items.Add("Suma de promedios: " + sumaPromedios().ToString("0.00"));
            lstR.Items.Add("Promedio mas alto: " + promedioMasAlto().ToString("0.00"));
            lstR.Items.Add("Promedio mas bajo: " + promedioMasBajo().ToString("0.00"));
            lstR.Items.Add("Total de aprobados: " + totalAprobados().ToString("0.00"));
            lstR.Items.Add("Total de desaprobados: " + totalDesaprobados().ToString("0.00"));
        }
    }
}
