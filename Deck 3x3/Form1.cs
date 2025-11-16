using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Deck_3x3
{
    public partial class Form1 : Form
    {
        private bool[] botonVacio; // Array para mantener el estado de cada botón
       

        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            botonVacio = new bool[9]; // Cambiado a 9 botones
        }

        private void Boton_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Button boton = sender as Button;

                if (boton != null)
                {
                    if (boton.BackgroundImage != null)
                    {
                        // Mostrar mensaje de confirmación
                        DialogResult resultado = MessageBox.Show(
                            "¿Está seguro de que quiere quitar la imagen y la ruta del programa?",
                            "Confirmar",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (resultado == DialogResult.Yes)
                        {
                            // Eliminar la imagen y la ruta
                            boton.BackgroundImage = null;
                            boton.Tag = null; // Limpia cualquier dato de ruta
                            botonVacio[Array.IndexOf(GetBotones(), boton)] = true; // Marcar como vacío
                            MessageBox.Show("Se ha quitado la imagen y la ruta del programa.");
                        }
                    }
                    else
                    {
                        // Mostrar mensaje para agregar un nuevo botón
                        DialogResult resultado = MessageBox.Show(
                            "No hay imagen ni ruta asociada. ¿Quiere agregar un nuevo botón?",
                            "Agregar botón",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (resultado == DialogResult.Yes)
                        {
                            AgregarBoton(boton); // Llama al método directamente
                        }
                    }
                }
            }
        }

        private void AgregarBoton(Button boton)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Asignar el ícono del ejecutable al botón
                string rutaExe = openFileDialog.FileName;
                boton.BackgroundImage = Icon.ExtractAssociatedIcon(rutaExe)?.ToBitmap();
                boton.Tag = rutaExe; // Asignar la ruta del ejecutable al Tag del botón
                botonVacio[Array.IndexOf(GetBotones(), boton)] = false; // Marcar como no vacío
            }
        }

        private void LimpiarEventos(Button boton)
        {
            // Solo limpia el evento Click si hay una ruta asociada
            if (boton.Tag != null)
            {
                boton.Click -= button_Click; // Desuscribimos el evento `Click` general
            }
        }

        private void button_Click(object sender, EventArgs e)
        {
            Button boton = sender as Button;
            int index = Array.IndexOf(GetBotones(), boton); // Obtener el índice del botón

            if (boton != null && !botonVacio[index]) // Comprobar si el botón no está vacío
            {
                string rutaPrograma = boton.Tag.ToString();
                try
                {
                    Process.Start(rutaPrograma);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo abrir el programa. Error: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("No hay ruta asociada a este botón.");
            }
        }

        private Button[] GetBotones()
        {
            return new Button[]
            {
            button1, button2, button3, button4,
            button5, button6, button7, button8,
            button9 // Solo 9 botones
            };
        }

        private void cargarToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Text files (*.txt)|*.txt";
            openFileDialog1.Title = "Cargar configuración de botones";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string rutaArchivo = openFileDialog1.FileName;
                    Properties.Settings.Default.Save(); // Guarda los settings

                    string[] configuraciones = System.IO.File.ReadAllLines(openFileDialog1.FileName);
                    Button[] botones = GetBotones(); // Método para obtener todos los botones

                    // Restablece cada botón a su estado vacío antes de cargar la configuración
                    foreach (Button boton in botones)
                    {
                        boton.BackgroundImage = null; // Limpia la imagen
                        boton.Tag = null; // Limpia la ruta asociada
                        botonVacio[Array.IndexOf(botones, boton)] = true; // Marca como vacío
                    }

                    // Ahora carga la nueva configuración desde el archivo
                    for (int i = 0; i < botones.Length && i < configuraciones.Length; i++)
                    {
                        string[] partes = configuraciones[i].Split(';');
                        if (partes.Length == 2)
                        {
                            string imagenBase64 = partes[0];
                            string rutaEjecutable = partes[1];

                            // Decodificar la imagen Base64 y asignarla
                            if (!string.IsNullOrEmpty(imagenBase64))
                            {
                                byte[] imageBytes = Convert.FromBase64String(imagenBase64);
                                using (var ms = new System.IO.MemoryStream(imageBytes))
                                {
                                    botones[i].BackgroundImage = Image.FromStream(ms);
                                }
                            }

                            botones[i].Tag = rutaEjecutable; // Asignar la ruta del ejecutable al Tag del botón
                            botonVacio[i] = string.IsNullOrEmpty(rutaEjecutable); // Marcar como vacío si no hay ruta
                        }
                    }

                    MessageBox.Show("Configuración cargada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar la configuración: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void guardarToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "Text files (*.txt)|*.txt";
            saveFileDialog1.Title = "Guardar configuración de botones";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    List<string> configuraciones = new List<string>();
                    Button[] botones = GetBotones(); // Método para obtener todos los botones

                    foreach (Button btn in botones)
                    {
                        string rutaEjecutable = btn.Tag?.ToString() ?? "Sin ruta";
                        string imagenBase64 = "";

                        if (btn.BackgroundImage != null)
                        {
                            using (var ms = new System.IO.MemoryStream())
                            {
                                btn.BackgroundImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                byte[] imageBytes = ms.ToArray();
                                imagenBase64 = Convert.ToBase64String(imageBytes);
                            }
                        }

                        configuraciones.Add($"{imagenBase64};{rutaEjecutable}");
                    }

                    System.IO.File.WriteAllLines(saveFileDialog1.FileName, configuraciones);
                    MessageBox.Show("Configuración guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar la configuración: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CambiarFondoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Crear el cuadro de diálogo para seleccionar archivo
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                // Establecer el filtro para solo mostrar imágenes
                openFileDialog.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Selecciona una imagen de fondo";

                // Establecer la carpeta por defecto que se abrirá
                openFileDialog.InitialDirectory = @"C:\Users\Popo\Desktop\Fondos";

                // Verificar si el usuario selecciona una imagen
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Obtener la ruta de la imagen seleccionada
                        string imagePath = openFileDialog.FileName;
                        Console.WriteLine($"Ruta de la imagen seleccionada: {imagePath}");

                        // Intentar cargar la imagen desde el archivo seleccionado
                        Image selectedImage = Image.FromFile(imagePath);

                        // Establecer la imagen como fondo del Panel
                        this.panel1.BackgroundImage = selectedImage;

                        // Ajustar la imagen para que ocupe todo el Panel
                        this.panel1.BackgroundImageLayout = ImageLayout.Stretch;

                        // Mostrar mensaje confirmando que la imagen se cargó correctamente
                        MessageBox.Show("Imagen de fondo cambiada exitosamente.", "Cambio de fondo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        // Manejar el error si la imagen no se puede cargar
                        MessageBox.Show("Error al cargar la imagen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            // Asignar el mismo método a todos los botones
            for (int i = 1; i <= 9; i++) // Cambiar el rango de 1 a 9
            {
                Button btn = this.Controls.Find("button" + i, true).FirstOrDefault() as Button;
                if (btn != null)
                {
                    btn.Click += button_Click;
                    btn.MouseDown += Boton_MouseDown; // También asigna el evento MouseDown
                    botonVacio[i - 1] = true; // Asumimos que todos están vacíos al principio
                }
            }
        }

        private void abrirDeck4x4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Mostrar mensaje para preguntar si desea abrir en el modo 3x3
            DialogResult resultado = MessageBox.Show(
                "¿Quiere abrir el lanzador Standard de 16 botones?",
                "Abrir modo 3x3",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                try 
                {
                    string rutaDelEjecutable = @"C:\Users\Usuario\Desktop\Nueva carpeta\BellaTomas_P2\BellaTomas_P2\Deck 4x4\bin\Debug\FINALFINALFINALFINALFINAL.exe"; // Ajusta la ruta según tu configuración
                    Process.Start(rutaDelEjecutable);
                    this.Hide();
                    this.Close(); // Cierra el formulario original cuando se cierra form1
                }
                catch (Exception ex)
                {
                    // Manejar el error si la imagen no se puede cargar
                    MessageBox.Show("Error al abrir deck 4x4: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
    }
}

