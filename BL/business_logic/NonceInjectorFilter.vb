' In NonceInjectorFilter.vb
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Public Class NonceInjectorFilter
    Inherits Stream
    Private ReadOnly _originalStream As Stream
    Private ReadOnly _nonce As String
    Private _cacheStream As New MemoryStream()
    Public Sub New(ByVal originalStream As Stream, ByVal nonce As String)
        _originalStream = originalStream
        _nonce = nonce
    End Sub
    Public Overrides Sub Write(ByVal buffer As Byte(), ByVal offset As Integer, ByVal count As Integer)
        _cacheStream.Write(buffer, offset, count) ' Capture the output
    End Sub
    Public Overrides Sub Flush()
        If _cacheStream.Length > 0 Then
            _cacheStream.Position = 0
            Dim html As String = New StreamReader(_cacheStream).ReadToEnd()

            ' Inject nonce into script tags that don't already have nonce
            Dim scriptRegex As New Regex("<script(?![^>]*nonce=)([^>]*)>", RegexOptions.IgnoreCase)
            html = scriptRegex.Replace(html, $"<script nonce=""{_nonce}""$1>")

            ' Inject nonce into style tags that don't already have nonce
            Dim styleRegex As New Regex("<style(?![^>]*nonce=)([^>]*)>", RegexOptions.IgnoreCase)
            html = styleRegex.Replace(html, $"<style nonce=""{_nonce}""$1>")

            Dim outputBuffer As Byte() = Encoding.UTF8.GetBytes(html)
            _originalStream.Write(outputBuffer, 0, outputBuffer.Length)
            _cacheStream.SetLength(0) ' Clear cache
        End If
        _originalStream.Flush()
    End Sub
#Region "Required Stream Implementation"
    Public Overrides ReadOnly Property CanRead As Boolean
        Get
            Return _originalStream.CanRead
        End Get
    End Property
    Public Overrides ReadOnly Property CanSeek As Boolean
        Get
            Return _originalStream.CanSeek
        End Get
    End Property
    Public Overrides ReadOnly Property CanWrite As Boolean
        Get
            Return _originalStream.CanWrite
        End Get
    End Property
    Public Overrides ReadOnly Property Length As Long
        Get
            Return _originalStream.Length
        End Get
    End Property
    Public Overrides Property Position As Long
        Get
            Return _originalStream.Position
        End Get
        Set(ByVal value As Long)
            _originalStream.Position = value
        End Set
    End Property
    Public Overrides Function Seek(ByVal offset As Long, ByVal origin As SeekOrigin) As Long
        Return _originalStream.Seek(offset, origin)
    End Function
    Public Overrides Sub SetLength(ByVal value As Long)
        _originalStream.SetLength(value)
    End Sub
    Public Overrides Function Read(ByVal buffer As Byte(), ByVal offset As Integer, ByVal count As Integer) As Integer
        Return _originalStream.Read(buffer, offset, count)
    End Function
#End Region
End Class


