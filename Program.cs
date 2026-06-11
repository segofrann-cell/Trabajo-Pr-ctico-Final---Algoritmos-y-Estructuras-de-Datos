using System;
using System.Collections.Generic; // genericos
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

        public class MaxHeap
        {
            public Dato[] datos;
            public int posActual = 0;

            public MaxHeap(int dimension)
            {
                datos = new Dato[dimension];
            }

            public void Agregar (Dato dato)
            {
                datos[posActual] = dato;
                FiltrarHaciaArriba(datos, posActual);
                posActual++;
            }
            private void FiltrarHaciaArriba(Dato[] heap, int indice)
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
            public Dato Eliminar()
            {
                if (posActual == 0) throw new InvalidOperationException();

                Dato maximo = datos[0];
                datos[0] = datos[posActual - 1];
                posActual--;

                FiltrarHaciaAbajo(datos, 0);

                return maximo;
            }
            private void FiltrarHaciaAbajo(Dato[] heap, int indice)
            {
                while (true)
                {
                    int izquierda = indice * 2 + 1;
                    int derecha = indice * 2 + 2;
                    int mayor = indice;

                    if (izquierda < posActual && heap[izquierda].frecuencia > heap[mayor].frecuencia) mayor = izquierda;

                    if (derecha < posActual && heap[derecha].frecuencia > heap[mayor].frecuencia) mayor = derecha;

                    if (mayor == indice) break;

                    Dato temporal = heap[indice];
                    heap[indice] = heap[mayor];
                    heap[mayor] = temporal;
                    indice = mayor;
                }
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
            MaxHeap heap = GenerarHeap(datos);
            string camino = ("Camino a la hoja más izquierda: ");
            int i = 0; // Raíz

            if (heap.posActual == 0) return "Heap vacío";

            while (i < heap.posActual)
            {
                camino += heap.datos[i].nombre;
                int hijoIzquierdo = (2 * i) + 1; // Posición del hijo izquierdo en el array

                if (hijoIzquierdo < heap.posActual)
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
            MaxHeap heap = GenerarHeap(datos);
            string resultado = ("Estructura del Heap por niveles:\n");

            int nivel = 0;
            int maxNodosNivel = 1;
            int nodosContados = 0;

            for (int i = 0; i < heap.posActual; i++)
            {
                resultado += ("[Nivel ") + nivel + ("] ") + heap.datos[i].nombre + (" (") + heap.datos[i].frecuencia + (")\n");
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
        private MaxHeap GenerarHeap(List<string> datos)
        {
            MaxHeap heap = new MaxHeap(datos.Count);

            Dictionary<string, int> conteo = new Dictionary<string, int>();
            foreach (string palabra in datos)
            {
                if (conteo.ContainsKey(palabra)) conteo[palabra]++;
                else conteo[palabra] = 1;
            }
            foreach (var par in conteo)
            {
                heap.Agregar(new Dato(par.Value, par.Key));
            }
            
            return heap;
        }

        // PUNTO 1: BUSCAR CON HEAP 
        public void BuscarConHeap(List<string> datos, int cantidad, List<Dato> collected)
        {
            if (datos != null && datos.Count > 0)
            {
                MaxHeap heap = GenerarHeap(datos);
                int limite = Math.Min(cantidad, heap.posActual-1);
                collected.Clear();

                for (int i = 0; i < limite; i++)
                {
                    collected.Add(heap.Eliminar());
                }
                Console.WriteLine("Lista de los {0} string's que más se repiten (mayor a menor):", limite);

                foreach (Dato m in collected)
                {
                    Console.WriteLine("- " + m.ToString());
                }
            }
            else Console.WriteLine("La lista no tiene elementos o no está inicializada.");
        }

        // PUNTO 2: BUSCAR CON ORDENAMIENTO (BUBBLE SORT)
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

            // Bubble Sort
            BubbleSort(listaParaOrdenar);
            collected.Clear();

            int limite = Math.Min(cantidad, listaParaOrdenar.Count);
            for (int i = 0; i < limite; i++)
            {
                collected.Add(listaParaOrdenar[i]);
            }

            Console.WriteLine("Lista de los {0} string's que más se repiten (mayor a menor):", limite);

            foreach (Dato m in collected)
            {
                Console.WriteLine("- " + m.ToString());
            }
        }
        private void BubbleSort(List<Dato> datos)
        {
            int n = datos.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (datos[j].frecuencia < datos[j + 1].frecuencia)
                    {
                        Dato temp = datos[j];
                        datos[j] = datos[j + 1];
                        datos[j + 1] = temp;
                    }
                }
            }
        }
    }
}
