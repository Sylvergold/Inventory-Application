Imports System.Data.Common
Imports System.Data.SqlClient

Public Class Form1
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim id As Integer = txtId.Text
        Dim name As String = txtName.Text
        Dim address As String = txtAddress.Text
        Dim city As String = cbbCity.Text
        Dim age As Double = txtAge.Text
        Dim sex As String = ""
        If rbMale.Checked = True Then
            sex = rbMale.Text
        Else
            sex = rbFemale.Text
        End If
        Dim query As String = "Insert into Inventory_Tab values (@id, @name, @address, @city, @age, @sex)"
        Using con As SqlConnection = New SqlConnection("Data Source=SYLVERGOLD\SQLEXPRESS;Initial Catalog=InventoryManagement_DB;Integrated Security=True;TrustServerCertificate=True")
            Using cmd As SqlCommand = New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.Parameters.AddWithValue("@name", name)
                cmd.Parameters.AddWithValue("@address", address)
                cmd.Parameters.AddWithValue("@city", city)
                cmd.Parameters.AddWithValue("@age", age)
                cmd.Parameters.AddWithValue("@sex", sex)
                con.Open()
                cmd.ExecuteNonQuery()
                con.Close()
                MessageBox.Show("Successfully added")
                BindData()
            End Using
        End Using
    End Sub
    Private Sub BindData()
        Dim query As String = "Select * from Inventory_Tab"
        Using con As SqlConnection = New SqlConnection("Data Source=SYLVERGOLD\SQLEXPRESS;Initial Catalog=InventoryManagement_DB;Integrated Security=True;TrustServerCertificate=True")
            Using cmd As SqlCommand = New SqlCommand(query, con)
                Using da As New SqlDataAdapter()
                    da.SelectCommand = cmd
                    Using dt As New DataTable()
                        da.Fill(dt)
                        DataGridView1.DataSource = dt

                    End Using
                End Using
            End Using
        End Using
    End Sub

    Private Sub lblget_Click(sender As Object, e As EventArgs) Handles lblGet.Click
        Dim id As Integer = txtId.Text
        Dim query As String = "Select * from Inventory_tab where ID = @id"
        Using con As SqlConnection = New SqlConnection("Data Source=SYLVERGOLD\SQLEXPRESS;Initial Catalog=InventoryManagement_DB;Integrated Security=True;TrustServerCertificate=True")
            Using cmd As SqlCommand = New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@id", id)
                Using da As New SqlDataAdapter()
                    da.SelectCommand = cmd
                    Using dt As New DataTable()
                        da.Fill(dt)
                        If dt.Rows.Count > 0 Then
                            txtName.Text = dt.Rows(0)(1).ToString()
                            txtAddress.Text = dt.Rows(0)(2).ToString()
                            cbbCity.Text = dt.Rows(0)(3).ToString()
                            txtAge.Text = dt.Rows(0)(4).ToString()
                            If dt.Rows(0)(5).ToString() = "Male" Then
                                rbMale.Checked = True
                            End If
                        Else
                            txtName.Text = ""
                            txtAddress.Text = ""
                            txtAge.Text = ""
                        End If
                    End Using
                End Using
            End Using
        End Using
    End Sub

    Private Sub lblUpdate_Click(sender As Object, e As EventArgs) Handles lblUpdate.Click
        Dim id As Integer = txtId.Text
        Dim name As String = txtName.Text
        Dim address As String = txtAddress.Text
        Dim city As String = cbbCity.Text
        Dim age As Double = txtAge.Text
        Dim sex As String = ""
        If rbMale.Checked = True Then
            sex = rbMale.Text
        Else
            sex = rbFemale.Text
        End If
        Dim query As String = "Update Inventory_Tab set name = @name, address = @address, city = @city, age = @age, sex = @sex where ID = @id"
        Using con As SqlConnection = New SqlConnection("Data Source=SYLVERGOLD\SQLEXPRESS;Initial Catalog=InventoryManagement_DB;Integrated Security=True;TrustServerCertificate=True")
            Using cmd As SqlCommand = New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.Parameters.AddWithValue("@name", name)
                cmd.Parameters.AddWithValue("@address", address)
                cmd.Parameters.AddWithValue("@city", city)
                cmd.Parameters.AddWithValue("@age", age)
                cmd.Parameters.AddWithValue("@sex", sex)
                con.Open()
                cmd.ExecuteNonQuery()
                con.Close()
                MessageBox.Show("Successfully Updated")
                BindData()
            End Using
        End Using

    End Sub

    Private Sub lblDelete_Click(sender As Object, e As EventArgs) Handles lblDelete.Click

        Dim id As Integer = txtId.Text
        Dim name As String = txtName.Text
        Dim address As String = txtAddress.Text
        Dim city As String = cbbCity.Text
        Dim age As Double = txtAge.Text
        Dim sex As String = ""
        If rbMale.Checked = True Then
            sex = rbMale.Text
        Else
            sex = rbFemale.Text
        End If
        Dim query As String = "Delete Inventory_Tab where ID = @id"
        Using con As SqlConnection = New SqlConnection("Data Source=SYLVERGOLD\SQLEXPRESS;Initial Catalog=InventoryManagement_DB;Integrated Security=True;TrustServerCertificate=True")
            Using cmd As SqlCommand = New SqlCommand(query, con)
                cmd.Parameters.AddWithValue("@id", id)
                con.Open()
                cmd.ExecuteNonQuery()
                con.Close()
                MessageBox.Show("Successfully Deleted")
                BindData()
            End Using
        End Using

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BindData()
    End Sub
End Class
