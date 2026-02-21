using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROYECTO_21_FEB
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public class Incidente
        {
            public string TipoIncidente { get; set; }
            public string Descripcion { get; set; }
            public int Nivel_de_Gravedad { get; set; }
            public string Ubicacion { get; set; }
            public Incidente(string tipo, string desc, int NvG, string ubi)
            {
                TipoIncidente = tipo;
                Descripcion = desc;
                Nivel_de_Gravedad = NvG;
                Ubicacion = ubi;

            }
            public virtual string Atender()
            {
                return "La ayuda va en camino";
            }

           
        }
        public class Policia : Incidente
        {
            public Policia(string tipo, string desc, int NvG, string ubi) : base(tipo, desc, NvG, ubi)
            {
            }
            public override string Atender()
            {
                return "Hemos mandado a una patrulla a su ubicacion";
            }

            public override string ToString()
            {
                return $"Tipo: {TipoIncidente} Descripción: {Descripcion} Gravedad: {Nivel_de_Gravedad} Ubicación:  {Ubicacion} ";
            }
        }
        public class Bomberos : Incidente
        {
            public Bomberos(string tipo, string desc, int NvG, string ubi) : base(tipo, desc, NvG, ubi)
            {
            }
            public override string Atender()
            {
                return "Hemos mandado a los bomberos al lugar del Incidente";
            }
            public override string ToString()
            {
                return $"Tipo: {TipoIncidente} Descripción: {Descripcion} Gravedad: {Nivel_de_Gravedad} Ubicación: {Ubicacion}";
            }
        }
        public class Ambulancia : Incidente
        {
            public Ambulancia(string tipo, string desc, int NvG, string ubi) : base(tipo, desc, NvG, ubi)
            {
            }
            public override string Atender()
            {
                return "Hemos mandado una ambulancia al lugar del Incidente";
            }
            public override string ToString()
            {
                return $"Tipo: {TipoIncidente} Descripción: {Descripcion} Gravedad: {Nivel_de_Gravedad} Ubicación: {Ubicacion}";
            }
        }
        public List<Policia> policias = new List<Policia>();
        public List<Bomberos> bomberos = new List<Bomberos>();
        public List<Ambulancia> ambulancias = new List<Ambulancia>();
        private void btnalarma_Click(object sender, EventArgs e)
        {
            string incidente = txtincidente.Text;
            string descripcion = txtdescripcion.Text;
            int NvG = Convert.ToInt32(txtNvG.Text);
            string UBI = txtUBI.Text;
            if (btnpolicia.Checked)
            {
                Policia policia = new Policia
                (
                  incidente,
                  descripcion,
                  NvG,
                  UBI
                );

                MessageBox.Show(policia.Atender());
                policias.Add(policia);
                txtincidente.Clear();
                txtdescripcion.Clear();
                txtNvG.Clear();
                txtUBI.Clear();
            }
            else if (btnbomberos.Checked)
            {

                Bomberos bombero = new Bomberos
                (
                incidente,
                  descripcion,
                  NvG,
                  UBI
                );
                MessageBox.Show(bombero.Atender());
                bomberos.Add(bombero);
                txtincidente.Clear();
                txtdescripcion.Clear();
                txtNvG.Clear();
                txtUBI.Clear();
            }
            else if (btnambulancia.Checked)
            {
                Ambulancia ambulancia = new Ambulancia
               (
                incidente,
                  descripcion,
                  NvG,
                  UBI
               );
                MessageBox.Show(ambulancia.Atender());
                ambulancias.Add(ambulancia);
                txtincidente.Clear();
                txtdescripcion.Clear();
                txtNvG.Clear();
                txtUBI.Clear();
            }
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            string datos = "=== Incidentes Registrados ===\n\n";
            
           
            foreach (var p in policias)
                datos += p.ToString() + "\n";

            
            foreach (var b in bomberos)
                datos += b.ToString() + "\n";

           
            foreach (var a in ambulancias)
                datos += a.ToString() + "\n";



            if (datos == "=== Incidentes ===\n\n")
                datos += "No hay incidentes registrados";

            MessageBox.Show(datos);
        }
    }
}
