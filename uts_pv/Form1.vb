Public Class Form1

    ' Fungsi helper untuk format Rupiah
    Private Function FormatRupiah(nilai As Decimal) As String
        Return "Rp. " & String.Format("{0:N0}", nilai)
    End Function

    Private Sub btnHitung_Click(sender As Object, e As EventArgs) Handles btnHitung.Click
        ' Validasi input
        If String.IsNullOrWhiteSpace(txtNamaBarang.Text) Then
            MessageBox.Show("Nama barang harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNamaBarang.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtHargaSatuan.Text) Then
            MessageBox.Show("Harga satuan harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHargaSatuan.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtJumlah.Text) Then
            MessageBox.Show("Jumlah barang harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtJumlah.Focus()
            Return
        End If

        ' Validasi angka
        Dim hargaSatuan As Decimal
        Dim jumlah As Integer

        If Not Decimal.TryParse(txtHargaSatuan.Text, hargaSatuan) Then
            MessageBox.Show("Harga satuan harus berupa angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHargaSatuan.Focus()
            Return
        End If

        If Not Integer.TryParse(txtJumlah.Text, jumlah) Then
            MessageBox.Show("Jumlah harus berupa angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtJumlah.Focus()
            Return
        End If

        If hargaSatuan <= 0 Then
            MessageBox.Show("Harga satuan harus lebih dari 0!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHargaSatuan.Focus()
            Return
        End If

        If jumlah <= 0 Then
            MessageBox.Show("Jumlah harus lebih dari 0!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtJumlah.Focus()
            Return
        End If

        ' Hitung total harga
        Dim totalHarga As Decimal = hargaSatuan * jumlah
        txtTotalHarga.Text = FormatRupiah(totalHarga)

        ' Validasi uang bayar jika sudah diisi
        If Not String.IsNullOrWhiteSpace(txtUangBayar.Text) Then
            Dim uangBayar As Decimal
            If Decimal.TryParse(txtUangBayar.Text, uangBayar) Then
                If uangBayar < totalHarga Then
                    MessageBox.Show("Uang bayar tidak cukup!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtUangBayar.Focus()
                    Return
                End If

                Dim kembalian As Decimal = uangBayar - totalHarga
                txtKembalian.Text = FormatRupiah(kembalian)

                ' Tampilkan struk pembelian
                TampilkanStruk(txtNamaBarang.Text, hargaSatuan, jumlah, totalHarga, uangBayar, kembalian)
            Else
                MessageBox.Show("Uang bayar harus berupa angka!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtUangBayar.Focus()
            End If
        Else
            MessageBox.Show("Silakan masukkan uang bayar untuk menyelesaikan transaksi.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtUangBayar.Focus()
        End If
    End Sub

    Private Sub btnUlang_Click(sender As Object, e As EventArgs) Handles btnUlang.Click
        ' Bersihkan semua input
        txtNamaBarang.Clear()
        txtHargaSatuan.Clear()
        txtJumlah.Clear()
        txtTotalHarga.Clear()
        txtUangBayar.Clear()
        txtKembalian.Clear()
        lstStruk.Items.Clear()
        txtNamaBarang.Focus()
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Dim result As DialogResult = MessageBox.Show("Apakah Anda yakin ingin keluar?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub TampilkanStruk(namaBarang As String, hargaSatuan As Decimal, jumlah As Integer, totalHarga As Decimal, uangBayar As Decimal, kembalian As Decimal)
        lstStruk.Items.Clear()
        lstStruk.Items.Add("================================")
        lstStruk.Items.Add("       STRUK PEMBELIAN")
        lstStruk.Items.Add("================================")
        lstStruk.Items.Add("")
        lstStruk.Items.Add("Tanggal: " & DateTime.Now.ToString("dd/MM/yyyy"))
        lstStruk.Items.Add("Waktu  : " & DateTime.Now.ToString("HH:mm:ss"))
        lstStruk.Items.Add("")
        lstStruk.Items.Add("--------------------------------")
        lstStruk.Items.Add("Nama Barang  : " & namaBarang)
        lstStruk.Items.Add("Harga Satuan : " & FormatRupiah(hargaSatuan))
        lstStruk.Items.Add("Jumlah       : " & jumlah.ToString())
        lstStruk.Items.Add("--------------------------------")
        lstStruk.Items.Add("")
        lstStruk.Items.Add("Total Harga  : " & FormatRupiah(totalHarga))
        lstStruk.Items.Add("Uang Bayar   : " & FormatRupiah(uangBayar))
        lstStruk.Items.Add("Kembalian    : " & FormatRupiah(kembalian))
        lstStruk.Items.Add("")
        lstStruk.Items.Add("================================")
        lstStruk.Items.Add("  Terima kasih atas kunjungan")
        lstStruk.Items.Add("         Anda!")
        lstStruk.Items.Add("================================")
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set fokus ke textbox pertama saat form dimuat
        txtNamaBarang.Focus()
    End Sub

    ' Event untuk validasi input angka pada textbox harga dan jumlah
    Private Sub txtHargaSatuan_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtHargaSatuan.KeyPress
        ' Hanya menerima angka, backspace, dan titik desimal
        If Not Char.IsDigit(e.KeyChar) And e.KeyChar <> ChrW(Keys.Back) And e.KeyChar <> "." Then
            e.Handled = True
        End If

        ' Mencegah lebih dari satu titik desimal
        If e.KeyChar = "." And txtHargaSatuan.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtJumlah_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtJumlah.KeyPress
        ' Hanya menerima angka dan backspace
        If Not Char.IsDigit(e.KeyChar) And e.KeyChar <> ChrW(Keys.Back) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtUangBayar_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUangBayar.KeyPress
        ' Hanya menerima angka, backspace, dan titik desimal
        If Not Char.IsDigit(e.KeyChar) And e.KeyChar <> ChrW(Keys.Back) And e.KeyChar <> "." Then
            e.Handled = True
        End If

        ' Mencegah lebih dari satu titik desimal
        If e.KeyChar = "." And txtUangBayar.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub

    ' Event untuk tombol Enter pada textbox
    Private Sub txtNamaBarang_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNamaBarang.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtHargaSatuan.Focus()
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub txtHargaSatuan_KeyDown(sender As Object, e As KeyEventArgs) Handles txtHargaSatuan.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtJumlah.Focus()
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub txtJumlah_KeyDown(sender As Object, e As KeyEventArgs) Handles txtJumlah.KeyDown
        If e.KeyCode = Keys.Enter Then
            txtUangBayar.Focus()
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub txtUangBayar_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUangBayar.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnHitung.PerformClick()
            e.SuppressKeyPress = True
        End If
    End Sub

End Class
