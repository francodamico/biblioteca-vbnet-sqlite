Imports System.Data.SQLite
Imports System.Globalization
Imports System.IO

' Conexión con la base SQLite y procedimientos de uso general:
' ejecución de consultas, fecha actual, limpieza de textos y mensajes de error.
Module ModConexion

    Public Const RUTA_BASE As String = "C:\data\biblioteca.db"

    ' Códigos de error de SQLite que se informan con un mensaje propio.
    Private Const SQLITE_BUSY As Integer = 5
    Private Const SQLITE_LOCKED As Integer = 6
    Private Const SQLITE_READONLY As Integer = 8
    Private Const SQLITE_CORRUPT As Integer = 11
    Private Const SQLITE_CANTOPEN As Integer = 14
    Private Const SQLITE_CONSTRAINT As Integer = 19
    Private Const SQLITE_NOTADB As Integer = 26

    ' Indica si el archivo de la base está en la ruta esperada.
    Public Function ExisteBase() As Boolean
        Return File.Exists(RUTA_BASE)
    End Function

    ' Crea y abre una conexión nueva. Se usa siempre dentro de un Using
    ' para que se cierre al terminar cada operación.
    Public Function ObtenerConexion() As SQLiteConnection
        Dim cadena As String = "Data Source=" & RUTA_BASE & ";Version=3;Foreign Keys=True;FailIfMissing=True;"
        Dim cn As New SQLiteConnection(cadena)
        Try
            cn.Open()
        Catch
            cn.Dispose()
            Throw
        End Try
        Return cn
    End Function

    ' Comprueba que la base se pueda abrir y que tenga la tabla Libros.
    Public Sub ProbarConexion()
        Using cn As SQLiteConnection = ObtenerConexion()
            Using cmd As New SQLiteCommand("SELECT COUNT(*) FROM Libros", cn)
                cmd.ExecuteScalar()
            End Using
        End Using
    End Sub

    ' Crea un parámetro para las consultas parametrizadas.
    Public Function Parametro(nombre As String, valor As Object) As SQLiteParameter
        Dim p As New SQLiteParameter(nombre)
        p.Value = valor
        Return p
    End Function

    ' Ejecuta un SELECT y devuelve el resultado en un DataTable.
    Public Function EjecutarConsulta(sql As String, ParamArray parametros() As SQLiteParameter) As DataTable
        Dim tabla As New DataTable()
        Using cn As SQLiteConnection = ObtenerConexion()
            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddRange(parametros)
                Using adaptador As New SQLiteDataAdapter(cmd)
                    adaptador.Fill(tabla)
                End Using
            End Using
        End Using
        Return tabla
    End Function

    ' Ejecuta un INSERT, UPDATE o DELETE y devuelve la cantidad de filas afectadas.
    Public Function EjecutarComando(sql As String, ParamArray parametros() As SQLiteParameter) As Integer
        Using cn As SQLiteConnection = ObtenerConexion()
            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddRange(parametros)
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    ' Ejecuta una consulta que devuelve un único valor.
    Public Function EjecutarEscalar(sql As String, ParamArray parametros() As SQLiteParameter) As Object
        Using cn As SQLiteConnection = ObtenerConexion()
            Using cmd As New SQLiteCommand(sql, cn)
                cmd.Parameters.AddRange(parametros)
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    ' Fecha del día con el formato que usa la base (AAAA-MM-DD).
    Public Function FechaActual() As String
        Return Date.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
    End Function

    ' Quita los espacios del principio y del final y deja un solo
    ' espacio entre palabras. Si el texto es solo espacios devuelve "".
    Public Function LimpiarTexto(texto As String) As String
        If texto Is Nothing Then Return ""
        Dim separadores() As Char = {" "c, ControlChars.Tab}
        Dim palabras() As String = texto.Split(separadores, StringSplitOptions.RemoveEmptyEntries)
        Return String.Join(" ", palabras)
    End Function

    ' Muestra un mensaje de error comprensible para el usuario.
    Public Sub MostrarError(mensaje As String, ex As Exception)
        MessageBox.Show(mensaje & vbCrLf & vbCrLf & DescribirError(ex),
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    ' Traduce las excepciones más comunes a un texto entendible.
    Private Function DescribirError(ex As Exception) As String
        If TypeOf ex Is SQLiteException Then
            Dim codigo As Integer = CInt(DirectCast(ex, SQLiteException).ResultCode) And &HFF
            Select Case codigo
                Case SQLITE_CONSTRAINT
                    Return "Los datos no cumplen las reglas de la base de datos " &
                           "(campo vacío, libro con préstamo pendiente, libro con préstamos registrados o fecha no válida)."
                Case SQLITE_BUSY, SQLITE_LOCKED
                    Return "La base de datos está siendo usada por otro programa. Intente nuevamente."
                Case SQLITE_READONLY
                    Return "La base de datos es de solo lectura. Verifique los permisos de la carpeta C:\data."
                Case SQLITE_CANTOPEN
                    Return "No se pudo abrir la base de datos en " & RUTA_BASE & "."
                Case SQLITE_CORRUPT, SQLITE_NOTADB
                    Return "El archivo " & RUTA_BASE & " no es una base de datos válida o está dañado."
                Case Else
                    Return "Error de base de datos: " & ex.Message
            End Select
        End If

        If TypeOf ex Is DllNotFoundException OrElse TypeOf ex Is FileNotFoundException OrElse TypeOf ex Is BadImageFormatException Then
            Return "Falta un archivo necesario para la aplicación (" & ex.Message & ")." & vbCrLf &
                   "Copie la carpeta completa del ejecutable, incluidas las carpetas x86 y x64."
        End If

        Return ex.Message
    End Function

End Module
