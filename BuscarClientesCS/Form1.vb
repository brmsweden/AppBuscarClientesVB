Imports System.Data.SqlClient
Imports ClosedXML.Excel
Imports System.IO


Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim conObj As New Conexion()
        Dim query As String = "
            SELECT 
                [secuencia] AS ID,
                CONCAT([p_nombre], ' ', [s_nombre], ' ', [p_apellido], ' ', [s_apellido]) AS NOMBRE,
                [identificacion] AS IDENTIFICACION,
                [identificacion_normal] AS IDENTIFICACION_NORMAL,
                [fecha_vencimiento] AS FECH_VENC,
                [archivo] AS ARCHIVO,
                [nivel_riesgo] AS NIVEL_RIESGO,
                [valor_riesgo] AS [VALOR_RIESGO]
            FROM [db_casinoseguro].[dbo].[CLIENTES];"

        Dim dt As New DataTable()

        Using con As SqlConnection = conObj.GetConnection()
            Using cmd As New SqlCommand(query, con)
                con.Open()
                Dim reader As SqlDataReader = cmd.ExecuteReader()
                dt.Load(reader)
            End Using
        End Using

        ' Agregar columna de estado
        If Not dt.Columns.Contains("EstadoImagen") Then
            dt.Columns.Add("EstadoImagen", GetType(String))
        End If

        ' Verificar existencia de archivos
        For Each row As DataRow In dt.Rows
            Dim ruta As String = row("ARCHIVO").ToString()
            If File.Exists(ruta) Then
                row("EstadoImagen") = "✅ Imagen encontrada"
            Else
                row("EstadoImagen") = "❌ No existe imagen"
            End If
        Next

        dgvClientes.DataSource = dt

        ' Ocultar columnas específicas
        dgvClientes.Columns("ID").Visible = False
        dgvClientes.Columns("IDENTIFICACION_NORMAL").Visible = False
        dgvClientes.Columns("IDENTIFICACION").Visible = False
        dgvClientes.Columns("NOMBRE").Visible = False
        dgvClientes.Columns("NIVEL_RIESGO").Visible = False
        dgvClientes.Columns("VALOR_RIESGO").Visible = False

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Using saveDlg As New SaveFileDialog()
                saveDlg.Filter = "Archivos Excel (*.xlsx)|*.xlsx"
                saveDlg.Title = "Guardar reporte de clientes"
                saveDlg.FileName = "Clientes.xlsx"

                If saveDlg.ShowDialog() = DialogResult.OK Then
                    Dim rutaArchivo As String = saveDlg.FileName

                    Using wb As New XLWorkbook()
                        Dim ws = wb.Worksheets.Add("Clientes")

                        ' Encabezados
                        For i As Integer = 0 To dgvClientes.Columns.Count - 1
                            ws.Cell(1, i + 1).Value = dgvClientes.Columns(i).HeaderText
                            ws.Cell(1, i + 1).Style.Font.Bold = True
                        Next

                        ' Datos
                        For i As Integer = 0 To dgvClientes.Rows.Count - 1
                            Dim filaColor As Boolean = False

                            For j As Integer = 0 To dgvClientes.Columns.Count - 1
                                Dim valor As Object = dgvClientes.Rows(i).Cells(j).Value
                                Dim texto As String = If(valor Is Nothing OrElse IsDBNull(valor), "", valor.ToString())
                                ws.Cell(i + 2, j + 1).Value = texto

                                ' Verificar si la fila debe resaltar
                                If dgvClientes.Columns(j).HeaderText = "EstadoImagen" AndAlso texto.Contains("❌") Then
                                    filaColor = True
                                End If
                            Next

                            ' Aplicar color de fondo si no hay imagen
                            If filaColor Then
                                ws.Range(i + 2, 1, i + 2, dgvClientes.Columns.Count).Style.Fill.BackgroundColor = XLColor.LightPink
                            End If
                        Next

                        ' Ajustar ancho de columnas
                        ws.Columns().AdjustToContents()

                        ' Guardar archivo
                        wb.SaveAs(rutaArchivo)
                    End Using

                    MessageBox.Show("Archivo exportado correctamente en: " & rutaArchivo,
                                    "Exportación exitosa",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al exportar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
