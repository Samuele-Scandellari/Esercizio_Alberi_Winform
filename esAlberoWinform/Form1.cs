namespace esAlberoWinform
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLeggi_Click(object sender, EventArgs e)
        {
            string path = txtPath.Text;
            if (!File.Exists(path))
            {
                MessageBox.Show("Il file non esiste.");
                return;
            }
            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                string[] parts = line.Split(' ');
                if (parts.Length != 2) 
                    continue;
                string padre = parts[0];
                string figlio = parts[1];
                if (padre == "NULL")
                {
                    trvAlbero.Nodes.Add(figlio);
                }
                else
                {
                    TreeNode nodoPadre = CercaNodo(null, padre);
                    if (nodoPadre == null)  //se non esiste la radice
                    {
                        nodoPadre = trvAlbero.Nodes.Add(padre);
                    }
                    nodoPadre.Nodes.Add(figlio);
                }
            }
            trvAlbero.ExpandAll();  //mostra tutto l'albero espandendo tutti i nodi
        }

        public TreeNode CercaNodo(TreeNode nodo, string testo)
        {
            if (nodo == null)   // parto dalla radice
                nodo = trvAlbero.Nodes[0];
            if (nodo.Text == testo)
                return nodo;
            foreach (TreeNode child in nodo.Nodes)
            {
                TreeNode trovato = CercaNodo(child, testo);
                if (trovato != null)
                    return trovato;
            }
            return null;
        }
    }
}
