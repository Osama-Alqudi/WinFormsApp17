Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Dim sqlcon As New SqlConnection("Data Source=DESKTOP-F1QTMTT;Initial Catalog=custmer;Integrated Security=True;Encrypt=False")

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        sqlcon.Open()
        Dim sqlcmd As New SqlCommand("select * from cum ", sqlcon)
        'sqlcmd.Parameters.AddWithValue("@name", )
        Dim dr As SqlDataReader = sqlcmd.ExecuteReader
        Dim dt As New DataTable

        dt.Load(dr)
        DataGridView1.DataSource = dt
        sqlcon.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        sqlcon.Open()
        Dim sqlcmd As New SqlCommand("select * from cum where name like '" & TextBox1.Text & "%' or id like '%" & TextBox1.Text & "%' or [age] like '%" & TextBox1.Text & "%' or [phone] like '%" & TextBox1.Text & "%' or [add] like '%" & TextBox1.Text & "%'", sqlcon)
        'sqlcmd.Parameters.AddWithValue("@name", )
        Dim dr As SqlDataReader = sqlcmd.ExecuteReader
        Dim dt As New DataTable
        dt.Load(dr)
        DataGridView1.DataSource = dt


        sqlcon.Close()
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub DataGridView1_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
        Dim s As String = DataGridView1.CurrentCell.Value
        TextBox2.Text = s
        sqlcon.Close()

        sqlcon.Open()

        Dim sqlcmd As New SqlCommand("select [id],age,phone,[add] from cum where name =@name", sqlcon)
        sqlcmd.Parameters.AddWithValue("@name", s)
        Dim dr As SqlDataReader = sqlcmd.ExecuteReader
        dr.Read()
        TextBox3.Text = dr(0)
        TextBox4.Text = dr(1)
        TextBox5.Text = dr(2)
        TextBox6.Text = dr(3)

        sqlcon.Close()




    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        sqlcon.Close()

        sqlcon.Open()

        Dim sqlcmd As New SqlCommand("update cum set name ='" & TextBox2.Text & "',age=" & TextBox4.Text & ",phone=" & TextBox5.Text & ",[add]='" & TextBox6.Text & "' where id=" & TextBox3.Text & "", sqlcon)
        sqlcmd.ExecuteReader()


        sqlcon.Close()
        sqlcon.Open()
        Dim sqlcmd1 As New SqlCommand("select * from cum ", sqlcon)
        Dim dr1 As SqlDataReader = sqlcmd.ExecuteReader
        Dim dt As New DataTable
        dt.Load(dr1)
        DataGridView1.DataSource = dt
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        TextBox6.Clear()
        TextBox7.Clear()
        sqlcon.Close()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        sqlcon.Open()

        Dim sqlcmd As New SqlCommand("insert into cum ([name],id,age,phone,[add]) Values (@name,@id,@age,@phone,@add)", sqlcon)

        sqlcmd.Parameters.AddWithValue("@name", TextBox2.Text)
        sqlcmd.Parameters.AddWithValue("@id", TextBox3.Text)
        sqlcmd.Parameters.AddWithValue("@age", TextBox4.Text)
        sqlcmd.Parameters.AddWithValue("@phone", TextBox5.Text)
        sqlcmd.Parameters.AddWithValue("@add", TextBox6.Text)
        sqlcmd.ExecuteReader()
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        TextBox6.Clear()
        TextBox7.Clear()


        sqlcon.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim dt1 As New DataTable
        dt1.Clear()
        DataGridView1.DataSource = dt1

        sqlcon.Open()



        Dim sqlcmd As New SqlCommand("delete from cum where id=" + TextBox3.Text + "", sqlcon)
        sqlcmd.ExecuteReader()

        sqlcon.Close()
        sqlcon.Open()
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        TextBox6.Clear()
        TextBox7.Clear()


        Dim sqlcmd1 As New SqlCommand("select * from cum ", sqlcon)
        'sqlcmd.Parameters.AddWithValue("@name", )
        Dim dr As SqlDataReader = sqlcmd1.ExecuteReader
        Dim dt As New DataTable
        dt.Load(dr)
        DataGridView1.DataSource = dt
        sqlcon.Close()

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        sqlcon.Open()
        Dim sqlcmd As New SqlCommand("select count(name) from cum where name='" + TextBox7.Text + "'", sqlcon)
        Dim x As Integer = sqlcmd.ExecuteScalar()
        If x > 1 Then
            MessageBox.Show(x)


        End If





        sqlcon.Close()



    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Visible = False


        Form2.Show()









    End Sub
End Class
'Private Sub DataGridView1_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
'    Dim s As String = DataGridView1.CurrentCell.Value
'    TextBox1.Text = s
'    sqlcon.Open()
'    Dim sqlcmd As New SqlCommand("select [add] from cum where name=@name", sqlcon)
'    sqlcmd.Parameters.AddWithValue("@name", s)
'    TextBox2.Text = sqlcmd.ExecuteScalar

'    sqlcon.Close()




