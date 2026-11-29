namespace PostresPro.Escritorio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            FormClientes formulario = new FormClientes();
            formulario.ShowDialog();
        }

        private void btnPedidos_Click(object sender, EventArgs e)
        {
            FormPedidos formulario = new FormPedidos();
            formulario.ShowDialog();
        }
    }
}
