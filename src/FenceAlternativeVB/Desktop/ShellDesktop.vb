Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Runtime.InteropServices
Imports FenceAlternative.Native
Imports FenceAlternative.Util
Imports FenceAlternative.Native.Win32

Namespace Desktop

    ''' <summary>Un'icona del desktop: identificativo stabile (percorso), nome visibile e posizione a schermo.</summary>
    ''' <remarks>In C# era un record; VB non ha i record, quindi è una classe immutabile.</remarks>
    Friend NotInheritable Class DesktopItem
        Public Sub New(id As String, name As String, screen As Point)
            Me.Id = id
            Me.Name = name
            Me.Screen = screen
        End Sub

        Public ReadOnly Property Id As String
        Public ReadOnly Property Name As String
        Public ReadOnly Property Screen As Point
    End Class

    ''' <summary>
    ''' Collegamento alla vista del desktop di Esplora risorse tramite IFolderView2.
    ''' Le posizioni sono sempre restituite e accettate in coordinate schermo (pixel fisici).
    ''' </summary>
    Friend NotInheritable Class ShellDesktop
        Implements IDisposable

        Private _windows As IShellWindows
        Private _shellView As IShellView
        Private _view As IFolderView2
        Private _pidls As New Dictionary(Of String, IntPtr)(StringComparer.OrdinalIgnoreCase)

        Private _defViewHwnd As IntPtr
        Private _listViewHwnd As IntPtr

        Public Property DefViewHwnd As IntPtr
            Get
                Return _defViewHwnd
            End Get
            Private Set(value As IntPtr)
                _defViewHwnd = value
            End Set
        End Property

        Public Property ListViewHwnd As IntPtr
            Get
                Return _listViewHwnd
            End Get
            Private Set(value As IntPtr)
                _listViewHwnd = value
            End Set
        End Property

        Public ReadOnly Property IsConnected As Boolean
            Get
                Return _view IsNot Nothing AndAlso ListViewHwnd <> IntPtr.Zero AndAlso IsWindow(ListViewHwnd)
            End Get
        End Property

        Public Function Connect() As Boolean
            Disconnect()
            Dim disp As Object = Nothing
            Dim browserObj As Object = Nothing
            Try
                Dim type = System.Type.GetTypeFromCLSID(ShellGuids.CLSID_ShellWindows, True)
                _windows = DirectCast(Activator.CreateInstance(type), IShellWindows)

                Dim loc As Object = ShellGuids.CSIDL_DESKTOP
                Dim root As Object = Nothing
                Dim hwndDummy As Integer
                disp = _windows.FindWindowSW(loc, root, ShellGuids.SWC_DESKTOP, hwndDummy, ShellGuids.SWFO_NEEDDISPATCH)
                If disp Is Nothing Then Throw New InvalidOperationException("Desktop non trovato (FindWindowSW)")

                Dim sp = DirectCast(disp, IComServiceProvider)
                Dim sid = ShellGuids.SID_STopLevelBrowser
                Dim iid = ShellGuids.IID_IShellBrowser
                Dim hr As Integer = sp.QueryService(sid, iid, browserObj)
                If hr < 0 Then Marshal.ThrowExceptionForHR(hr)

                Dim sv As IShellView = Nothing
                DirectCast(browserObj, IShellBrowser).QueryActiveShellView(sv)
                _shellView = sv
                _view = DirectCast(sv, IFolderView2)
                Dim defView As IntPtr
                sv.GetWindow(defView)
                DefViewHwnd = defView
                ListViewHwnd = FindWindowEx(defView, IntPtr.Zero, "SysListView32", Nothing)
                If ListViewHwnd = IntPtr.Zero Then Throw New InvalidOperationException("ListView del desktop non trovata")

                Log.Info($"Collegato al desktop: DefView=0x{DefViewHwnd.ToInt64():X} ListView=0x{ListViewHwnd.ToInt64():X}")
                Return True
            Catch ex As Exception
                Log.Error("Collegamento al desktop non riuscito", ex)
                Disconnect()
                Return False
            Finally
                If browserObj IsNot Nothing AndAlso Marshal.IsComObject(browserObj) Then Marshal.ReleaseComObject(browserObj)
                If disp IsNot Nothing AndAlso Marshal.IsComObject(disp) Then Marshal.ReleaseComObject(disp)
            End Try
        End Function

        Public Sub Disconnect()
            FreePidls(_pidls)
            _pidls = New Dictionary(Of String, IntPtr)(StringComparer.OrdinalIgnoreCase)
            If _shellView IsNot Nothing Then
                Try
                    Marshal.FinalReleaseComObject(_shellView)
                Catch
                End Try
            End If
            If _windows IsNot Nothing Then
                Try
                    Marshal.FinalReleaseComObject(_windows)
                Catch
                End Try
            End If
            _shellView = Nothing
            _view = Nothing
            _windows = Nothing
            DefViewHwnd = IntPtr.Zero
            ListViewHwnd = IntPtr.Zero
        End Sub

        ''' <summary>
        ''' Disattiva "Disponi automaticamente" e "Allinea alla griglia", necessari per posizionare liberamente le icone.
        ''' Restituisce true se è stato cambiato qualcosa.
        ''' </summary>
        Public Function EnsureFreePositioning() As Boolean
            If _view Is Nothing Then Return False
            Const mask As UInteger = ShellGuids.FWF_AUTOARRANGE Or ShellGuids.FWF_SNAPTOGRID
            Dim flags As UInteger
            _view.GetCurrentFolderFlags(flags)
            If (flags And mask) = 0UI Then Return False
            _view.SetCurrentFolderFlags(mask, 0UI)
            Log.Info($"Disattivati 'Disponi automaticamente'/'Allinea alla griglia' (flag precedenti 0x{flags:X})")
            Return True
        End Function

        Public Function GetFolderFlags() As UInteger
            If _view Is Nothing Then Return 0UI
            Dim flags As UInteger
            _view.GetCurrentFolderFlags(flags)
            Return flags
        End Function

        ''' <summary>Riporta "Disponi automaticamente" e "Allinea alla griglia" ai valori indicati.</summary>
        Public Sub SetFolderFlags(flags As UInteger)
            Const mask As UInteger = ShellGuids.FWF_AUTOARRANGE Or ShellGuids.FWF_SNAPTOGRID
            _view?.SetCurrentFolderFlags(mask, flags And mask)
        End Sub

        ''' <summary>Dimensione delle icone del desktop (32 piccole, 48 medie, 96 grandi), in pixel a 96 DPI.</summary>
        Public Function GetIconSize() As Integer
            Try
                If _view Is Nothing Then Return 48
                Dim mode, iconSize As Integer
                _view.GetViewModeAndIconSize(mode, iconSize)
                Return If(iconSize >= 16 AndAlso iconSize <= 256, iconSize, 48)
            Catch
                Return 48
            End Try
        End Function

        ''' <summary>Equivale a premere F5 sul desktop.</summary>
        Public Sub RefreshView()
            _shellView?.Refresh()
        End Sub

        ''' <summary>Distanza fra le icone (dimensione di una cella), in pixel.</summary>
        Public Function GetSpacing() As Size
            If _view Is Nothing Then Return New Size(76, 100)
            Dim pt As WinPoint
            _view.GetSpacing(pt)
            If pt.X <= 0 OrElse pt.Y <= 0 Then Return New Size(76, 100)
            Return New Size(pt.X, pt.Y)
        End Function

        Private Function ListOrigin() As Point
            Dim p As New WinPoint(0, 0)
            ClientToScreen(ListViewHwnd, p)
            Return New Point(p.X, p.Y)
        End Function

        ''' <summary>Legge tutte le icone con la loro posizione. Lancia un'eccezione se Esplora risorse non risponde.</summary>
        Public Function GetItems() As List(Of DesktopItem)
            If _view Is Nothing Then Throw New InvalidOperationException("Non collegato al desktop")
            Dim count As Integer
            _view.ItemCount(ShellGuids.SVGIO_ALLVIEW, count)
            Dim origin = ListOrigin()
            Dim list As New List(Of DesktopItem)(count)
            Dim pidls As New Dictionary(Of String, IntPtr)(StringComparer.OrdinalIgnoreCase)
            Try
                For i As Integer = 0 To count - 1
                    Dim pidl As IntPtr
                    _view.Item(i, pidl)
                    If pidl = IntPtr.Zero Then Continue For
                    Dim id = ShellNative.GetName(pidl, ShellGuids.SIGDN_DESKTOPABSOLUTEPARSING)
                    If String.IsNullOrEmpty(id) OrElse pidls.ContainsKey(id) Then
                        Marshal.FreeCoTaskMem(pidl)
                        Continue For
                    End If
                    Dim name = If(ShellNative.GetName(pidl, ShellGuids.SIGDN_NORMALDISPLAY), id)
                    Dim pt As WinPoint
                    _view.GetItemPosition(pidl, pt)
                    pidls(id) = pidl
                    list.Add(New DesktopItem(id, name, New Point(pt.X + origin.X, pt.Y + origin.Y)))
                Next
            Catch
                FreePidls(pidls)
                Throw
            End Try
            FreePidls(_pidls)
            _pidls = pidls
            Return list
        End Function

        ''' <summary>Sposta le icone indicate (coordinate schermo). Le icone sconosciute vengono ignorate.</summary>
        Public Sub SetPositions(targets As IReadOnlyList(Of (Id As String, Screen As Point)))
            If _view Is Nothing OrElse targets.Count = 0 Then Return
            Dim origin = ListOrigin()
            Dim pidls As New List(Of IntPtr)(targets.Count)
            Dim pts As New List(Of WinPoint)(targets.Count)
            For Each target In targets
                Dim pidl As IntPtr
                If Not _pidls.TryGetValue(target.Id, pidl) Then Continue For
                pidls.Add(pidl)
                pts.Add(New WinPoint(target.Screen.X - origin.X, target.Screen.Y - origin.Y))
            Next
            If pidls.Count = 0 Then Return
            _view.SelectAndPositionItems(CUInt(pidls.Count), pidls.ToArray(), pts.ToArray(), ShellGuids.SVSI_POSITIONITEM)
        End Sub

        Private Shared Sub FreePidls(pidls As Dictionary(Of String, IntPtr))
            For Each p In pidls.Values
                Marshal.FreeCoTaskMem(p)
            Next
            pidls.Clear()
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            Disconnect()
        End Sub

    End Class

End Namespace
