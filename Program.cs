using System;
using System.Collections.Generic;
using System.Diagnostics; // Necesario para medir los tiempos con Stopwatch

namespace PROYECTO_FINAL_AGORTIMOS
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<string> listaDeDatos = new List<string>();
            Estrategia estrategia = new Estrategia();

            // Imprimimos los resultados de las consultas por consola.
            Console.WriteLine(estrategia.Consulta1(listaDeDatos));
            Console.WriteLine(estrategia.Consulta2(listaDeDatos));
            Console.WriteLine(estrategia.Consulta3(listaDeDatos));
        }
    }

    public class Estrategia
    {
        public class Dato
        {
            //atributos
            public string nombre { get; set; }
            public int frecuencia { get; set; }

            public Dato() { }

            // Constructor 
            public Dato(int f, string n)
            {
                this.frecuencia = f;
                this.nombre = n;
            }

            public override string ToString() //Polimorfismo
            {
                return nombre + (" (") + frecuencia + (" la mayor cantidad de ocurrencias)");
            }
        }

        // 1: COMPARATIVA DE TIEMPOS  
        public String Consulta1(List<string> datos)
        {
            Stopwatch sw = new Stopwatch();
            List<Dato> collected = new List<Dato>();

            // Medimos el tiempo del algoritmo Heap
            sw.Start();
            BuscarConHeap(datos, 5, collected);
            sw.Stop();
            long tiempoHeap = sw.ElapsedMilliseconds;

            // Reiniciamos y medimos el método de Ordenamiento
            collected.Clear();
            sw.Restart();
            BuscarConOrden(datos, 5, collected);
            sw.Stop();
            long tiempoOrden = sw.ElapsedMilliseconds;

            return ("[Consulta 1] Tiempo Heap: ") + tiempoHeap + ("ms | Tiempo Ordenamiento: ") + tiempoOrden + ("ms");
        }

        //  CONSULTA 2: CAMINO A LA HOJA IZQUIERDA  
        public String Consulta2(List<string> datos)
        {
            // Generamos el Heap para analizarlo sin desarmarlo
            List<Dato> heap = GenerarHeapParaConsultas(datos);
            string camino = ("Camino a la hoja más izquierda: ");
            int i = 0; // Raíz

            while (i < heap.Count)
            {
                camino += heap[i].nombre;
                int hijoIzquierdo = (2 * i) + 1; // Posición del hijo izquierdo en el array

                if (hijoIzquierdo < heap.Count)
                {
                    camino += (" -> ");
                    i = hijoIzquierdo; // Bajamos por la izquierda
                }
                else break;
            }
            return camino;
        }

        // CONSULTA 3: VISUALIZACIÓN POR NIVELES  
        public String Consulta3(List<string> datos)
        {
            List<Dato> heap = GenerarHeapParaConsultas(datos);
            string resultado = ("Estructura del Heap por niveles:\n");

            int nivel = 0;
            int maxNodosNivel = 1;
            int nodosContados = 0;

            for (int i = 0; i < heap.Count; i++)
            {
                resultado += ("[Nivel ") + nivel + ("] ") + heap[i].nombre + (" (") + heap[i].frecuencia + (")\n");
                nodosContados++;

                // Si completamos los nodos de este nivel, pasamos al siguiente
                if (nodosContados == maxNodosNivel)
                {
                    nivel++;
                    maxNodosNivel *= 2; // El siguiente nivel siempre tiene el doble de capacidad
                    nodosContados = 0;
                }
            }
            return resultado;
        }

        // Método auxiliar para construir el Heap base 
        private List<Dato> GenerarHeapParaConsultas(List<string> datos)
        {
            List<string> copia = new List<string>(datos);
            List<Dato> heap = new List<Dato>();

            while (copia.Count > 0)
            {
                int contador = 1;
                for (int i = copia.Count - 1; i >= 1; i--)
                {
                    if (copia[0] == copia[i])
                    {
                        contador++;
                        copia.RemoveAt(i);
                    }
                }
                Dato contenedor = new Dato(contador, copia[0]);
                heap.Add(contenedor);
                FiltrarHaciaArriba(heap, heap.Count - 1); // Sift-Up
                copia.RemoveAt(0);
            }
            return heap;
        }

        // PUNTO 1: BUSCAR CON HEAP 
        public void BuscarConHeap(List<string> datos, int cantidad, List<Dato> collected)
        {
            if (datos != null && datos.Count > 0)
            {
                List<Dato> heap = GenerarHeapParaConsultas(datos);
                int limite = Math.Min(cantidad, heap.Count);

                for (int i = 0; i < limite; i++)
                {
                    collected.Add(heap[0]); // El más repetido está en la raíz
                    heap[0] = heap[heap.Count - 1]; // Movemos el último a la cima
                    heap.RemoveAt(heap.Count - 1);

                    if (heap.Count > 0)
                    {
                        FiltrarHaciaAbajo(heap, 0); // Sift-Down
                    }
                }
            }
        }

        // PUNTO 2: BUSCAR CON ORDENAMIENTO (SELECTION SORT)
        public void BuscarConOrden(List<string> datos, int cantidad, List<Dato> collected)
        {
            Dictionary<string, int> conteo = new Dictionary<string, int>();
            foreach (string palabra in datos)
            {
                if (conteo.ContainsKey(palabra)) conteo[palabra]++;
                else conteo[palabra] = 1;
            }

            List<Dato> listaParaOrdenar = new List<Dato>();
            foreach (var par in conteo)
            {
                listaParaOrdenar.Add(new Dato(par.Value, par.Key));
            }

            int n = listaParaOrdenar.Count;
            for (int i = 0; i < n - 1; i++)
            {
                int maxIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (listaParaOrdenar[j].frecuencia > listaParaOrdenar[maxIndex].frecuencia)
                        maxIndex = j;
                }
                Dato temp = listaParaOrdenar[maxIndex];
                listaParaOrdenar[maxIndex] = listaParaOrdenar[i];
                listaParaOrdenar[i] = temp;
            }

            int limite = Math.Min(cantidad, listaParaOrdenar.Count);
            for (int i = 0; i < limite; i++)
            {
                collected.Add(listaParaOrdenar[i]);
            }
        }

        private void FiltrarHaciaArriba(List<Dato> heap, int indice)
        {
            while (indice > 0)
            {
                int padre = (indice - 1) / 2;
                if (heap[indice].frecuencia > heap[padre].frecuencia)
                {
                    Dato temporal = heap[indice];
                    heap[indice] = heap[padre];
                    heap[padre] = temporal;
                    indice = padre;
                }
                else break;
            }
        }

        private void FiltrarHaciaAbajo(List<Dato> heap, int indice)
        {
            while (true)
            {
                int izquierda = indice * 2 + 1;
                int derecha = indice * 2 + 2;
                int mayor = indice;

                if (izquierda < heap.Count && heap[izquierda].frecuencia > heap[mayor].frecuencia)
                    mayor = izquierda;

                if (derecha < heap.Count && heap[derecha].frecuencia > heap[mayor].frecuencia)
                    mayor = derecha;

                if (mayor == indice) break;

                Dato temporal = heap[indice];
                heap[indice] = heap[mayor];
                heap[mayor] = temporal;
                indice = mayor;
            }
        }
    }
}
