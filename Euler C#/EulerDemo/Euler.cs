using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace EulerDemo
{
    public partial class Euler : Form
    {
        private Graph graph;

        public Euler()
        {
            InitializeComponent();
        }

        private void btnAddVertex_Click(object sender, EventArgs e)
        {
            if (graph == null)
            {
                MessageBox.Show("Vui lòng nhấn 'Tạo Mới / Xóa Sạch' trước khi thêm đỉnh!");
                return;
            }

            string v = txtVertex.Text.Trim();
            if (graph.AddVertex(v))
            {
                lstVertices.Items.Add(v);
                txtVertex.Clear();
            }
            else
            {
                MessageBox.Show(" Đỉnh không hợp lệ hoặc đã tồn tại!");
            }
        }

        private void btnRemoveVertex_Click(object sender, EventArgs e)
        {
            if (graph == null)
            {
                MessageBox.Show("Vui lòng nhấn 'Tạo Mới / Xóa Sạch' trước khi xoá đỉnh!");
                return;
            }

            if (lstVertices.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn 1 đỉnh để xóa!");
                return;
            }

            string v = lstVertices.SelectedItem.ToString();
            graph.RemoveVertex(v);
            lstVertices.Items.Remove(v);

            //cập nhật danh sách cạnh
            lstEdges.Items.Clear();
            foreach (var (u, w) in graph.Edges)
                lstEdges.Items.Add($"{u}-{w}");

            MessageBox.Show($" Đã xóa đỉnh {v} và các cạnh liên quan!");
        }

        private void btnAddEdge_Click(object sender, EventArgs e)
        {
            if (graph == null)
            {
                MessageBox.Show("Vui lòng nhấn 'Tạo Mới / Xóa Sạch' trước khi thêm cạnh!");
                return;
            }

            string input = txtEdge.Text.Trim();
            if (string.IsNullOrEmpty(input) || !input.Contains('-'))
            {
                MessageBox.Show("Nhập đúng định dạng: A-B");
                return;
            }

            var parts = input.Split('-');
            string u = parts[0].Trim();
            string v = parts[1].Trim();

            if (graph.AddEdge(u, v))
            {
                lstEdges.Items.Add($"{u}-{v}");
                txtEdge.Clear();
            }
            else
            {
                MessageBox.Show(" Hai đỉnh phải tồn tại trước khi thêm cạnh!");
            }
        }

        private void btnRemoveEdge_Click(object sender, EventArgs e)
        {
            if (lstEdges.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn 1 cạnh để xóa!");
                return;
            }

            string selected = lstEdges.SelectedItem.ToString();
            var parts = selected.Split('-');
            string u = parts[0].Trim();
            string v = parts[1].Trim();

            if (graph.RemoveEdge(u, v))
            {
                lstEdges.Items.RemoveAt(lstEdges.SelectedIndex);
                MessageBox.Show($"Đã xóa cạnh {u}-{v}");
            }
        }

        private void btnEuler_Click(object sender, EventArgs e)
        {
            if (lstVertices.Items.Count == 0)
            {
                MessageBox.Show("Đồ thị rỗng. Vui lòng thêm đỉnh và cạnh!");
                return;
            }

            Graph tempGraph = new Graph(chkIsDirected.Checked);

            foreach (var item in lstVertices.Items)
            {
                tempGraph.AddVertex(item.ToString());
            }

            foreach (var item in lstEdges.Items)
            {
                string edgeString = item.ToString();
                string[] parts = edgeString.Split('-');

                if (parts.Length == 2)
                {
                    string u = parts[0].Trim();
                    string v = parts[1].Trim();
                    tempGraph.AddEdge(u, v);
                }
            }

            txtResult.Text = tempGraph.FindEuler();
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            graph = new Graph(chkIsDirected.Checked);

            lstVertices.Items.Clear();
            lstEdges.Items.Clear();
            txtVertex.Clear();
            txtEdge.Clear();
            txtResult.Clear();

            string graphType = chkIsDirected.Checked ? "CÓ HƯỚNG" : "VÔ HƯỚNG";
            MessageBox.Show($"Đã sẵn sàng để tạo đồ thị {graphType} mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}