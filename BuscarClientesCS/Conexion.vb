Imports System.Data.SqlClient

Public Class Conexion

    Private connectionString As String = "Server=PCDEVOPS\SQLEXPRESS2014;Database=databasetest;User Id=sa;Password=1234;"

    Public Function GetConnection() As SqlConnection
        Return New SqlConnection(connectionString)
    End Function

End Class
