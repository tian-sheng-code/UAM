Imports System.Collections.Generic

Public Class CacheManager

  Private Class CacheItem
    Public Data As Object = Nothing
    Public TimeOut As DateTime = Now
  End Class

  'to store application cache
  Private Shared _Cache As Dictionary(Of String, CacheItem) = New Dictionary(Of String, CacheItem)(StringComparer.CurrentCultureIgnoreCase)

  Public Shared Function HasKey(ByVal rStrKey As String) As Boolean
    If _Cache.ContainsKey(rStrKey) Then
      'Dim objCache As CacheItem = _Cache(rStrKey)
      'If objCache.TimeOut > Now Then
      Return True
      'Else
      '  _Cache.Remove(rStrKey)
      'End If
    End If

    Return False
  End Function

  Public Shared Function GetCache(ByVal rStrKey As String) As Object
    If HasKey(rStrKey) Then Return _Cache(rStrKey).Data
    Return Nothing
  End Function

  Public Shared Sub AddCache(ByVal rStrKey As String, ByRef rObj As Object, ByVal rIntTimeOutMinutes As Integer)
    If rObj Is Nothing Then Exit Sub
    Dim objCache As CacheItem = New CacheItem()
    objCache.Data = rObj
    objCache.TimeOut = DateAdd(DateInterval.Minute, rIntTimeOutMinutes, Now)
    _Cache(rStrKey) = objCache
  End Sub

  Public Shared Sub RemoveCache(ByVal rStrKey As String, Optional ByVal blnAllPrefix As Boolean = False)
    If blnAllPrefix Then
      Dim lst As List(Of String) = New List(Of String)()

      For Each strKey As String In _Cache.Keys
        If strKey.ToUpper().StartsWith(rStrKey) Or strKey.ToUpper.StartsWith(rStrKey.Replace("MASTER", "USER")) Then
          lst.Add(strKey)
        End If
      Next

      For Each strKey As String In lst
        _Cache.Remove(strKey)
      Next
    Else
      _Cache.Remove(rStrKey)
    End If

  End Sub


  Public Shared Sub RemoveAllCache()

    Dim lst As List(Of String) = New List(Of String)()

    For Each strKey As String In _Cache.Keys
      lst.Add(strKey)
    Next

    For Each strKey As String In lst
      _Cache.Remove(strKey)
    Next

  End Sub
End Class
