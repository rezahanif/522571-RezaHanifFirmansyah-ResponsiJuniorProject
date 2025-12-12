using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ResponsiJunpro
{
    public partial class MainForm : Form
    {

        private string connString = "Host=localhost;Port=5432;Username=postgres;Password=usti;Database=Responsi";

        private NpgsqlConnection conn;

        private string sql;

        private NpgsqlCommand cmd;
        public MainForm()
        {
            InitializeComponent();

            btn_insert.Click += btn_insert_Click;

            btn_update.Click += btn_update_Click;

            btn_delete.Click += btn_delete_Click;

            btn_load.Click += btn_Load_Click;

            dgvData.CellClick += dgvData_CellClick;
        }

        // ========================= LOAD DATA =========================

        private void btn_Load_Click(object sender, EventArgs e)

        {

            LoadData();

        }

        private void LoadData()

        {

            try

            {

                using (var conn = new NpgsqlConnection(connString))

                {

                    conn.Open();

                    sql = @"SELECT nama_dev, id_proyek, status_kontrak, fitur_selesai, jumlah_bug 

                            FROM developer";

                    using (var da = new NpgsqlDataAdapter(sql, conn))

                    {

                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        dgvData.DataSource = dt;

                    }

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show("Error Load: " + ex.Message);

            }

        }
        // ========================= INSERT =========================

        private void btn_insert_Click(object sender, EventArgs e)

        {

            try

            {

                conn = new NpgsqlConnection(connString);

                conn.Open();

                sql = "INSERT INTO karyawan (nama_dev, id_proyek,status_kontrak, fitur_selesai, jumlah_bug ) VALUES (@nama_dev, @id_proyek, @status_kontrak, @fitur_selesai, @jumlah_bug)";

                cmd = new NpgsqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@nama_dev", txt_nama.Text);

                cmd.Parameters.AddWithValue("@id_proyek", cb_proyek.Text);
                cmd.Parameters.AddWithValue("@status_kontrak", cb_status.Text);
                cmd.Parameters.AddWithValue("@fitur_selesai", txt_fitur.Text);
                cmd.Parameters.AddWithValue("@jumlah_bug", txt_bug.Text);


                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Inserted!");

                LoadData();

            }

            catch (Exception ex)

            {

                MessageBox.Show("Insert Error: " + ex.Message);

            }

        }

        // ========================= UPDATE =========================

        private void btn_update_Click(object sender, EventArgs e)

        {

            if (dgvData.SelectedRows.Count == 0)

            {

                MessageBox.Show("Pilih data dulu!");

                return;

            }

            string id = dgvData.SelectedRows[0].Cells["id_developer"].Value.ToString();

            try

            {

                conn = new NpgsqlConnection(connString);

                conn.Open();

                sql = @"UPDATE developer

                        SET nama_dev=@nama_dev, id_proyek=@id_proyek, status_kontrak=@status_kontrak, fitur_selesai=@fitur_selesai, jumlah_bug=@jumlah_bug

                        WHERE id_developer=@id";

                cmd = new NpgsqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@nama_dev", txt_nama.Text);

                cmd.Parameters.AddWithValue("@id_proyek", cb_proyek.Text);
                cmd.Parameters.AddWithValue("@status_kontrak", cb_status.Text);
                cmd.Parameters.AddWithValue("@fitur_selesai", txt_fitur.Text);
                cmd.Parameters.AddWithValue("@jumlah_bug", txt_bug.Text);

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Updated!");

                LoadData();

            }

            catch (Exception ex)

            {

                MessageBox.Show("Update Error: " + ex.Message);

            }

        }

        // ========================= DELETE =========================

        private void btn_delete_Click(object sender, EventArgs e)

        {

            if (dgvData.SelectedRows.Count == 0)

            {

                MessageBox.Show("Pilih data dulu!");

                return;

            }

            string id = dgvData.SelectedRows[0].Cells["id_developer"].Value.ToString();

            if (MessageBox.Show("Yakin delete?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.No)

                return;

            try

            {

                conn = new NpgsqlConnection(connString);

                conn.Open();

                sql = "DELETE FROM karyawan WHERE id_karyawan=@id";

                cmd = new NpgsqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Deleted!");

                LoadData();

            }

            catch (Exception ex)

            {

                MessageBox.Show("Delete Error: " + ex.Message);

            }

        }

        // ========================= GRID CLICK =========================

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)

        {

            if (e.RowIndex >= 0)

            {

                txt_nama.Text = dgvData.Rows[e.RowIndex].Cells["nama_dev"].Value.ToString();
               cb_proyek.Text = dgvData.Rows[e.RowIndex].Cells["id_proyek"].Value.ToString();

            }

        }


        // You can leave your unused event handlers here

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e) { }

        private void label4_Click(object sender, EventArgs e) { }

        private void label6_Click(object sender, EventArgs e) { }

    }
}
