Imports System.Data.SqlClient

Public Class Form2
    Dim sqlcon As New SqlConnection("Data Source=DESKTOP-F1QTMTT;Initial Catalog=custmer;Integrated Security=True;Encrypt=False")
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sqlcon.Open()

        Dim sqlcmd As New SqlCommand("select [name] from cum", sqlcon)
        Dim dr As SqlDataReader = sqlcmd.ExecuteReader


        While dr.Read
            ListBox1.Items.Add(dr("name"))
        End While
        sqlcon.Close()



    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        sqlcon.Open()

        Dim sqlcmd As New SqlCommand("select id,age,phone,[add] from cum where name ='" + ListBox1.SelectedItem + "'", sqlcon)
        Dim dr As SqlDataReader = sqlcmd.ExecuteReader
        dr.Read()

        TextBox1.Text = ListBox1.SelectedItem
        TextBox2.Text = dr("id")
        TextBox3.Text = dr("age")
        TextBox4.Text = dr("phone")
        TextBox5.Text = dr("add")

        sqlcon.Close()
    End Sub
End Class