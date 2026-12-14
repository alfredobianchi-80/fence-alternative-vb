Imports System
Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.ComTypes
Imports FenceAlternative.Native.Win32

' Interfacce COM e funzioni della shell di Windows.
' I metodi segnaposto ("_xxx") servono solo a mantenere l'ordine della vtable e non vanno chiamati.

Namespace Native

    Friend NotInheritable Class ShellGuids

        Private Sub New()
        End Sub

        Public Shared ReadOnly CLSID_ShellWindows As New Guid("9BA05972-F6A8-11CF-A442-00A0C90A8F39")
        Public Shared ReadOnly SID_STopLevelBrowser As New Guid("4C96BE40-915C-11CF-99D3-00AA004AE837")
        Public Shared ReadOnly IID_IShellBrowser As New Guid("000214E2-0000-0000-C000-000000000046")
        Public Shared ReadOnly IID_IShellFolder As New Guid("000214E6-0000-0000-C000-000000000046")
        Public Shared ReadOnly IID_IContextMenu As New Guid("000214E4-0000-0000-C000-000000000046")
        Public Shared ReadOnly IID_IDataObject As New Guid("0000010E-0000-0000-C000-000000000046")
        Public Shared ReadOnly IID_IImageList As New Guid("46EB5926-582E-4017-9FDF-E8998DAA0950")

        Public Const CSIDL_DESKTOP As Integer = 0
        Public Const SWC_DESKTOP As Integer = 8
        Public Const SWFO_NEEDDISPATCH As Integer = 1

        Public Const SVGIO_ALLVIEW As UInteger = &H2UI
        Public Const SVSI_POSITIONITEM As UInteger = &H80UI

        Public Const FWF_AUTOARRANGE As UInteger = &H1UI
        Public Const FWF_SNAPTOGRID As UInteger = &H80000UI

        Public Const SIGDN_NORMALDISPLAY As UInteger = &H0UI
        Public Const SIGDN_DESKTOPABSOLUTEPARSING As UInteger = &H80028000UI

    End Class

    <ComImport, Guid("85CB6900-4D95-11CF-960C-0080C7F4EE85"), InterfaceType(ComInterfaceType.InterfaceIsDual)>
    Friend Interface IShellWindows
        ReadOnly Property Count As Integer
        Function Item(index As Object) As <MarshalAs(UnmanagedType.IDispatch)> Object
        Function _NewEnum() As <MarshalAs(UnmanagedType.IUnknown)> Object
        Sub _Register()
        Sub _RegisterPending()
        Sub _Revoke()
        Sub _OnNavigate()
        Sub _OnActivated()
        Function FindWindowSW(<[In], MarshalAs(UnmanagedType.Struct)> ByRef pvarLoc As Object,
                              <[In], MarshalAs(UnmanagedType.Struct)> ByRef pvarLocRoot As Object,
                              swClass As Integer, <Out> ByRef pHwnd As Integer, swfwOptions As Integer) As <MarshalAs(UnmanagedType.IDispatch)> Object
    End Interface

    <ComImport, Guid("6D5140C1-7436-11CE-8034-00AA006009FA"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Friend Interface IComServiceProvider
        <PreserveSig>
        Function QueryService(ByRef guidService As Guid, ByRef riid As Guid, <MarshalAs(UnmanagedType.Interface), Out> ByRef ppvObject As Object) As Integer
    End Interface

    <ComImport, Guid("000214E2-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Friend Interface IShellBrowser
        Sub _GetWindow()
        Sub _ContextSensitiveHelp()
        Sub _InsertMenusSB()
        Sub _SetMenuSB()
        Sub _RemoveMenusSB()
        Sub _SetStatusTextSB()
        Sub _EnableModelessSB()
        Sub _TranslateAcceleratorSB()
        Sub _BrowseObject()
        Sub _GetViewStateStream()
        Sub _GetControlWindow()
        Sub _SendControlMsg()
        Sub QueryActiveShellView(<MarshalAs(UnmanagedType.Interface), Out> ByRef ppshv As IShellView)
    End Interface

    <ComImport, Guid("000214E3-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Friend Interface IShellView
        Sub GetWindow(<Out> ByRef phwnd As IntPtr)
        Sub _ContextSensitiveHelp()
        Sub _TranslateAccelerator()
        Sub _EnableModeless()
        Sub _UIActivate()
        Sub Refresh()
    End Interface

    <ComImport, Guid("1AF3A467-214F-4298-908E-06B03E0B39F9"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Friend Interface IFolderView2
        ' --- IFolderView ---
        Sub GetCurrentViewMode(<Out> ByRef pViewMode As UInteger)
        Sub SetCurrentViewMode(viewMode As UInteger)
        Sub _GetFolder()
        Sub Item(iItemIndex As Integer, <Out> ByRef ppidl As IntPtr)
        Sub ItemCount(uFlags As UInteger, <Out> ByRef pcItems As Integer)
        Sub _Items()
        Sub GetSelectionMarkedItem(<Out> ByRef piItem As Integer)
        Sub GetFocusedItem(<Out> ByRef piItem As Integer)
        Sub GetItemPosition(pidl As IntPtr, <Out> ByRef ppt As WinPoint)
        Sub GetSpacing(<Out> ByRef ppt As WinPoint)
        Sub GetDefaultSpacing(<Out> ByRef ppt As WinPoint)
        <PreserveSig> Function GetAutoArrange() As Integer
        Sub SelectItem(iItem As Integer, dwFlags As UInteger)
        Sub SelectAndPositionItems(cidl As UInteger,
            <[In], MarshalAs(UnmanagedType.LPArray, SizeParamIndex:=0)> apidl As IntPtr(),
            <[In], MarshalAs(UnmanagedType.LPArray, SizeParamIndex:=0)> apt As WinPoint(),
            dwFlags As UInteger)
        ' --- IFolderView2 ---
        Sub _SetGroupBy()
        Sub _GetGroupBy()
        Sub _SetViewProperty()
        Sub _GetViewProperty()
        Sub _SetTileViewProperties()
        Sub _SetExtendedTileViewProperties()
        Sub _SetText()
        Sub SetCurrentFolderFlags(dwMask As UInteger, dwFlags As UInteger)
        Sub GetCurrentFolderFlags(<Out> ByRef pdwFlags As UInteger)
        Sub _GetSortColumnCount()
        Sub _SetSortColumns()
        Sub _GetSortColumns()
        Sub _GetItem()
        Sub _GetVisibleItem()
        Sub _GetSelectedItem()
        Sub _GetSelection()
        Sub _GetSelectionState()
        Sub _InvokeVerbOnSelection()
        Sub _SetViewModeAndIconSize()
        Sub GetViewModeAndIconSize(<Out> ByRef pvm As Integer, <Out> ByRef piImageSize As Integer)
    End Interface

    <ComImport, Guid("000214E6-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Friend Interface IShellFolder
        Sub _ParseDisplayName()
        Sub _EnumObjects()
        Sub _BindToObject()
        Sub _BindToStorage()
        Sub _CompareIDs()
        Sub _CreateViewObject()
        Sub _GetAttributesOf()
        <PreserveSig>
        Function GetUIObjectOf(hwndOwner As IntPtr, cidl As UInteger,
            <[In], MarshalAs(UnmanagedType.LPArray, SizeParamIndex:=1)> apidl As IntPtr(),
            ByRef riid As Guid, rgfReserved As IntPtr, <MarshalAs(UnmanagedType.Interface), Out> ByRef ppv As Object) As Integer
        Sub _GetDisplayNameOf()
        <PreserveSig>
        Function SetNameOf(hwnd As IntPtr, pidl As IntPtr, <MarshalAs(UnmanagedType.LPWStr)> pszName As String, uFlags As UInteger, <Out> ByRef ppidlOut As IntPtr) As Integer
    End Interface

    <StructLayout(LayoutKind.Sequential)>
    Friend Structure CMINVOKECOMMANDINFOEX
        Public cbSize As Integer
        Public fMask As UInteger
        Public hwnd As IntPtr
        Public lpVerb As IntPtr
        Public lpParameters As IntPtr
        Public lpDirectory As IntPtr
        Public nShow As Integer
        Public dwHotKey As UInteger
        Public hIcon As IntPtr
        Public lpTitle As IntPtr
        Public lpVerbW As IntPtr
        Public lpParametersW As IntPtr
        Public lpDirectoryW As IntPtr
        Public lpTitleW As IntPtr
        Public ptInvoke As WinPoint
    End Structure

    <ComImport, Guid("000214E4-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Friend Interface IContextMenu
        <PreserveSig> Function QueryContextMenu(hmenu As IntPtr, indexMenu As UInteger, idCmdFirst As UInteger, idCmdLast As UInteger, uFlags As UInteger) As Integer
        <PreserveSig> Function InvokeCommand(ByRef pici As CMINVOKECOMMANDINFOEX) As Integer
        <PreserveSig> Function GetCommandString(idCmd As UIntPtr, uType As UInteger, pReserved As IntPtr, pszName As IntPtr, cchMax As UInteger) As Integer
    End Interface

    <ComImport, Guid("000214F4-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Friend Interface IContextMenu2
        <PreserveSig> Function QueryContextMenu(hmenu As IntPtr, indexMenu As UInteger, idCmdFirst As UInteger, idCmdLast As UInteger, uFlags As UInteger) As Integer
        <PreserveSig> Function InvokeCommand(ByRef pici As CMINVOKECOMMANDINFOEX) As Integer
        <PreserveSig> Function GetCommandString(idCmd As UIntPtr, uType As UInteger, pReserved As IntPtr, pszName As IntPtr, cchMax As UInteger) As Integer
        <PreserveSig> Function HandleMenuMsg(uMsg As UInteger, wParam As IntPtr, lParam As IntPtr) As Integer
    End Interface

    <ComImport, Guid("BCFCE0A0-EC17-11D0-8D10-00A0C90F2719"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Friend Interface IContextMenu3
        <PreserveSig> Function QueryContextMenu(hmenu As IntPtr, indexMenu As UInteger, idCmdFirst As UInteger, idCmdLast As UInteger, uFlags As UInteger) As Integer
        <PreserveSig> Function InvokeCommand(ByRef pici As CMINVOKECOMMANDINFOEX) As Integer
        <PreserveSig> Function GetCommandString(idCmd As UIntPtr, uType As UInteger, pReserved As IntPtr, pszName As IntPtr, cchMax As UInteger) As Integer
        <PreserveSig> Function HandleMenuMsg(uMsg As UInteger, wParam As IntPtr, lParam As IntPtr) As Integer
        <PreserveSig> Function HandleMenuMsg2(uMsg As UInteger, wParam As IntPtr, lParam As IntPtr, <Out> ByRef plResult As IntPtr) As Integer
    End Interface

    <ComImport, Guid("46EB5926-582E-4017-9FDF-E8998DAA0950"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Friend Interface IImageList
        Sub _Add()
        Sub _ReplaceIcon()
        Sub _SetOverlayImage()
        Sub _Replace()
        Sub _AddMasked()
        Sub _Draw()
        Sub _Remove()
        <PreserveSig> Function GetIcon(i As Integer, flags As Integer, <Out> ByRef picon As IntPtr) As Integer
    End Interface

    <StructLayout(LayoutKind.Sequential)>
    Friend Structure POINTL
        Public X As Integer
        Public Y As Integer
    End Structure

    <ComImport, Guid("00000122-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Friend Interface IOleDropTarget
        <PreserveSig> Function DragEnter(<[In], MarshalAs(UnmanagedType.Interface)> pDataObj As IDataObject, grfKeyState As UInteger, pt As POINTL, ByRef pdwEffect As UInteger) As Integer
        <PreserveSig> Function DragOver(grfKeyState As UInteger, pt As POINTL, ByRef pdwEffect As UInteger) As Integer
        <PreserveSig> Function DragLeave() As Integer
        <PreserveSig> Function Drop(<[In], MarshalAs(UnmanagedType.Interface)> pDataObj As IDataObject, grfKeyState As UInteger, pt As POINTL, ByRef pdwEffect As UInteger) As Integer
    End Interface

    <ComImport, Guid("B63EA76D-1F85-456F-A19C-48159EFA858B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Friend Interface IShellItemArray
        <PreserveSig>
        Function BindToHandler(pbc As IntPtr, ByRef bhid As Guid, ByRef riid As Guid, <MarshalAs(UnmanagedType.Interface), Out> ByRef ppv As Object) As Integer
        ' gli altri metodi non servono
    End Interface

    <ComImport, Guid("00000121-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)>
    Friend Interface IOleDropSource
        <PreserveSig> Function QueryContinueDrag(fEscapePressed As Integer, grfKeyState As UInteger) As Integer
        <PreserveSig> Function GiveFeedback(dwEffect As UInteger) As Integer
    End Interface

    ''' <summary>
    ''' Impostazioni di Esplora risorse (SHELLSTATE). Il primo campo contiene i bit delle opzioni;
    ''' il bit 0 è "Mostra elementi nascosti" (fShowAllObjects). Il resto è spazio riservato.
    ''' </summary>
    <StructLayout(LayoutKind.Sequential)>
    Friend Structure SHELLSTATE
        Public Flags1 As UInteger
        Public dwWin95Unused As UInteger
        Public uWin95Unused As UInteger
        Public lParamSort As Integer
        Public iSortDirection As Integer
        Public version As UInteger
        Public uNotUsed As UInteger
        Public Flags2 As UInteger
        Public Reserved1 As UInteger
        Public Reserved2 As UInteger
    End Structure

    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
    Friend Structure SHFILEINFO
        Public hIcon As IntPtr
        Public iIcon As Integer
        Public dwAttributes As UInteger
        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=260)> Public szDisplayName As String
        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=80)> Public szTypeName As String
    End Structure

    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
    Friend Structure SHFILEOPSTRUCT
        Public hwnd As IntPtr
        Public wFunc As UInteger
        <MarshalAs(UnmanagedType.LPWStr)> Public pFrom As String
        <MarshalAs(UnmanagedType.LPWStr)> Public pTo As String
        Public fFlags As UShort
        Public fAnyOperationsAborted As Boolean
        Public hNameMappings As IntPtr
        <MarshalAs(UnmanagedType.LPWStr)> Public lpszProgressTitle As String
    End Structure

    Friend NotInheritable Class ShellNative

        Private Sub New()
        End Sub

        Public Const DROPEFFECT_NONE As UInteger = 0UI, DROPEFFECT_COPY As UInteger = 1UI, DROPEFFECT_MOVE As UInteger = 2UI, DROPEFFECT_LINK As UInteger = 4UI
        Public Const MK_LBUTTON As UInteger = 1UI, MK_RBUTTON As UInteger = 2UI, MK_SHIFT As UInteger = 4UI, MK_CONTROL As UInteger = 8UI, MK_ALT As UInteger = &H20UI
        Public Const DRAGDROP_S_DROP As Integer = &H40100, DRAGDROP_S_CANCEL As Integer = &H40101, DRAGDROP_S_USEDEFAULTCURSORS As Integer = &H40102

        Public Const SHGFI_ICON As UInteger = &H100UI, SHGFI_DISPLAYNAME As UInteger = &H200UI, SHGFI_SYSICONINDEX As UInteger = &H4000UI, SHGFI_OVERLAYINDEX As UInteger = &H40UI,
            SHGFI_USEFILEATTRIBUTES As UInteger = &H10UI, SHGFI_TYPENAME As UInteger = &H400UI, FILE_ATTRIBUTE_DIRECTORY As UInteger = &H10UI, FILE_ATTRIBUTE_NORMAL As UInteger = &H80UI
        Public Const SHIL_LARGE As Integer = 0, SHIL_EXTRALARGE As Integer = 2, SHIL_JUMBO As Integer = 4
        Public Const ILD_TRANSPARENT As Integer = &H1

        Public Const CMF_NORMAL As UInteger = 0UI, CMF_CANRENAME As UInteger = &H10UI, CMF_EXTENDEDVERBS As UInteger = &H100UI
        Public Const CMIC_MASK_UNICODE As UInteger = &H4000UI, CMIC_MASK_PTINVOKE As UInteger = &H20000000UI, CMIC_MASK_SHIFT_DOWN As UInteger = &H10000000UI, CMIC_MASK_CONTROL_DOWN As UInteger = &H40000000UI
        Public Const GCS_VERBW As UInteger = 4UI

        Public Const FO_MOVE As UInteger = 1UI, FO_COPY As UInteger = 2UI, FO_DELETE As UInteger = 3UI
        Public Const FOF_ALLOWUNDO As UShort = &H40US, FOF_WANTNUKEWARNING As UShort = &H4000US

        Public Const SHGDN_INFOLDER As UInteger = 1UI, SHGDN_FOREDITING As UInteger = &H1000UI

        <DllImport("shell32.dll", PreserveSig:=False)>
        Public Shared Sub SHGetNameFromIDList(pidl As IntPtr, sigdnName As UInteger, <Out> ByRef ppszName As IntPtr)
        End Sub

        <DllImport("shell32.dll", CharSet:=CharSet.Unicode)>
        Public Shared Function SHParseDisplayName(pszName As String, pbc As IntPtr, <Out> ByRef ppidl As IntPtr, sfgaoIn As UInteger, <Out> ByRef psfgaoOut As UInteger) As Integer
        End Function

        <DllImport("shell32.dll")>
        Public Shared Function SHBindToParent(pidl As IntPtr, <[In]> ByRef riid As Guid, <MarshalAs(UnmanagedType.Interface), Out> ByRef ppv As Object, <Out> ByRef ppidlLast As IntPtr) As Integer
        End Function

        <DllImport("shell32.dll", CharSet:=CharSet.Unicode)>
        Public Shared Function SHGetFileInfo(pszPath As String, attrs As UInteger, ByRef psfi As SHFILEINFO, cbFileInfo As UInteger, uFlags As UInteger) As IntPtr
        End Function

        <DllImport("shell32.dll", EntryPoint:="#727")>
        Public Shared Function SHGetImageList(iImageList As Integer, ByRef riid As Guid, <MarshalAs(UnmanagedType.Interface), Out> ByRef ppv As IImageList) As Integer
        End Function

        ''' <summary>Gestore "oggetto dati" di un insieme di elementi (anche di cartelle diverse).</summary>
        Public Shared ReadOnly BHID_DataObject As New Guid("B8C0BD9F-ED24-455C-83E6-D5390C4FE8C4")

        <DllImport("shell32.dll")>
        Public Shared Function SHCreateShellItemArrayFromIDLists(cidl As UInteger,
            <[In], MarshalAs(UnmanagedType.LPArray, SizeParamIndex:=0)> rgpidl As IntPtr(),
            <MarshalAs(UnmanagedType.Interface), Out> ByRef ppsiItemArray As IShellItemArray) As Integer
        End Function

        <DllImport("shell32.dll")>
        Public Shared Function SHDoDragDrop(hwnd As IntPtr, <MarshalAs(UnmanagedType.Interface)> pdata As IDataObject, pdsrc As IntPtr, dwEffect As UInteger, <Out> ByRef pdwEffect As UInteger) As Integer
        End Function

        Public Const SSF_SHOWALLOBJECTS As UInteger = &H1UI

        <DllImport("shell32.dll")>
        Public Shared Sub SHGetSetSettings(ByRef lpss As SHELLSTATE, dwMask As UInteger, bSet As Boolean)
        End Sub

        <DllImport("shell32.dll")>
        Public Shared Sub SHChangeNotify(wEventId As Integer, uFlags As UInteger, dwItem1 As IntPtr, dwItem2 As IntPtr)
        End Sub
        Public Const SHCNE_ASSOCCHANGED As Integer = &H8000000

        <DllImport("shell32.dll", CharSet:=CharSet.Unicode)>
        Public Shared Function SHFileOperation(ByRef lpFileOp As SHFILEOPSTRUCT) As Integer
        End Function

        <DllImport("ole32.dll")>
        Public Shared Function RegisterDragDrop(hwnd As IntPtr, <MarshalAs(UnmanagedType.Interface)> target As IOleDropTarget) As Integer
        End Function

        <DllImport("ole32.dll")>
        Public Shared Function RevokeDragDrop(hwnd As IntPtr) As Integer
        End Function

        <DllImport("user32.dll")>
        Public Shared Function DestroyIcon(hIcon As IntPtr) As Boolean
        End Function

        Public Shared Function GetName(pidl As IntPtr, sigdn As UInteger) As String
            Try
                Dim p As IntPtr
                SHGetNameFromIDList(pidl, sigdn, p)
                Try
                    Return Marshal.PtrToStringUni(p)
                Finally
                    Marshal.FreeCoTaskMem(p)
                End Try
            Catch
                Return Nothing
            End Try
        End Function

    End Class

End Namespace
