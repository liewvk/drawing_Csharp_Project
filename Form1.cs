namespace drawing_Csharp_Project
{
    

       

    public partial class Form1 : Form
    {
        private Graphics graphics; // added field

        public Form1()
        {
                InitializeComponent();
                graphics = this.CreateGraphics(); // initialize
            //this.Paint += Form1_Paint;
        }

        private void btnRectangle_Click(object sender, EventArgs e)
        {
            graphics.FillRectangle(Brushes.Blue, 100, 100, 100, 50);
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            // Redraw persistent content here if needed.
            // Example: draw nothing to satisfy the event subscription.
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            graphics?.Dispose(); // clean up
            base.OnFormClosed(e);
        }
    }
}


