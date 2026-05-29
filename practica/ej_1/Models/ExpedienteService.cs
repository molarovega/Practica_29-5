using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ej_1.Models
{
    internal class ExpedienteService
    {

        string[] nombres;
        string[] DNIs;
        double[] montos;
        int contador;

        public ExpedienteService()
        {
            nombres = new string[100];
            DNIs = new string[100];
            montos = new double[100];
            contador = 0;
        }

        public void RegistrarExpediente(string nombre, string dni, double monto)
        {
            for (int i=0; i < contador; i++) 
            {
                nombres[i] = nombre;
                DNIs[i] = dni;
                montos[i] = monto;
                contador++;
            }
        }
        public double CalcularTotal()
        {
            return 0;
        }
        public double VerMayor()
        {
            return 0;
        }

        public int VerCantidadIngresados()
        {
            return 0;
        }
        public string VerExpedientes(int idx)
        {
            return nombres[0];
        }
        public string[] VerExpedientes()
        {
            return nombres;
        }
    }
}
