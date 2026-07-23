namespace C3AGUILUZ
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCalcularPromedioClicked(object sender, EventArgs e)
        {
            // Intentar convertir los 5 campos a números
            bool v1 = double.TryParse(txtNota1.Text, out double n1);
            bool v2 = double.TryParse(txtNota2.Text, out double n2);
            bool v3 = double.TryParse(txtNota3.Text, out double n3);
            bool v4 = double.TryParse(txtNota4.Text, out double n4);
            bool v5 = double.TryParse(txtNota5.Text, out double n5);

            // Verificar que todas las entradas sean válidas
            if (v1 && v2 && v3 && v4 && v5)
            {
                // Cálculo del promedio
                double promedio = (n1 + n2 + n3 + n4 + n5) / 5.0;

                lblResultado.TextColor = Color.FromArgb("#4ADE80"); // Verde fino / neón suave
                lblResultado.Text = $"Promedio Final: {promedio:F2}";
            }
            else
            {
                lblResultado.TextColor = Color.FromArgb("#F87171"); // Rojo suave
                lblResultado.Text = "Por favor ingrese las 5 calificaciones correctamente";
            }
        }
    }
}