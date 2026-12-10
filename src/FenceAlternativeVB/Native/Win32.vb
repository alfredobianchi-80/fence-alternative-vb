Imports System
Imports System.Runtime.InteropServices

Namespace Native

    ''' <summary>Dichiarazioni Win32 usate dall'applicazione.</summary>
    ''' <remarks>
    ''' In VB i nomi non distinguono maiuscole e minuscole: le strutture POINT e SIZE di Win32 si chiamano qui
    ''' WinPoint e WinSize, per non confondersi con System.Drawing.Point e System.Drawing.Size.
    ''' </remarks>
    Friend NotInheritable Class Win32

        Private Sub New()
        End Sub

        ' ---- Strutture ----
        <StructLayout(LayoutKind.Sequential)>
        Public Structure WinPoint
            Public X As Integer
            Public Y As Integer
            Public Sub New(x As Integer, y As Integer)
                Me.X = x
                Me.Y = y
            End Sub
        End Structure

        <StructLayout(LayoutKind.Sequential)>
        Public Structure RECT
            Public Left, Top, Right, Bottom As Integer
            Public ReadOnly Property Width As Integer
                Get
                    Return Right - Left
                End Get
            End Property
            Public ReadOnly Property Height As Integer
                Get
                    Return Bottom - Top
                End Get
            End Property
        End Structure

        <StructLayout(LayoutKind.Sequential)>
        Public Structure WINDOWPOS
            Public hwnd As IntPtr
            Public hwndInsertAfter As IntPtr
            Public x, y, cx, cy As Integer
            Public flags As UInteger
        End Structure

        <StructLayout(LayoutKind.Sequential)>
        Public Structure PAINTSTRUCT
            Public hdc As IntPtr
            Public fErase As Boolean
            Public rcPaint As RECT
            Public fRestore As Boolean
            Public fIncUpdate As Boolean
            <MarshalAs(UnmanagedType.ByValArray, SizeConst:=32)>
            Public rgbReserved As Byte()
        End Structure

        ''' <summary>MSLLHOOKSTRUCT.flags: evento generato da un programma (SendInput), non dal mouse.</summary>
        Public Const LLMHF_INJECTED As UInteger = &H1UI

        ' ---- SendInput (solo mouse) ----
        <StructLayout(LayoutKind.Sequential)>
        Public Structure MOUSEINPUT
            Public dx As Integer
            Public dy As Integer
            Public mouseData As UInteger
            Public dwFlags As UInteger
            Public time As UInteger
            Public dwExtraInfo As IntPtr
        End Structure

        ''' <summary>INPUT con il solo ramo del mouse (stessa dimensione e allineamento della struttura di Windows).</summary>
        <StructLayout(LayoutKind.Sequential)>
        Public Structure MOUSEINPUTRECORD
            Public type As UInteger
            Public mi As MOUSEINPUT
        End Structure

        Public Const INPUT_MOUSE As UInteger = 0UI
        Public Const MOUSEEVENTF_RIGHTDOWN As UInteger = &H8UI
        Public Const MOUSEEVENTF_RIGHTUP As UInteger = &H10UI

        <DllImport("user32.dll", SetLastError:=True)>
        Public Shared Function SendInput(nInputs As UInteger, <MarshalAs(UnmanagedType.LPArray)> inputs As MOUSEINPUTRECORD(), cbSize As Integer) As UInteger
        End Function

        <DllImport("user32.dll")>
        Public Shared Function GetAsyncKeyState(vKey As Integer) As Short
        End Function

        <StructLayout(LayoutKind.Sequential)>
        Public Structure MSLLHOOKSTRUCT
            Public pt As WinPoint
            Public mouseData As UInteger
            Public flags As UInteger
            Public time As UInteger
            Public dwExtraInfo As IntPtr
        End Structure

        ' ---- Costanti messaggi ----
        Public Const WM_DESTROY As Integer = &H2
        Public Const WM_MOVE As Integer = &H3
        Public Const WM_SIZE As Integer = &H5
        Public Const WM_PAINT As Integer = &HF
        Public Const WM_ERASEBKGND As Integer = &H14
        Public Const WM_SETTINGCHANGE As Integer = &H1A
        Public Const WM_MOUSEACTIVATE As Integer = &H21
        Public Const WM_WINDOWPOSCHANGING As Integer = &H46
        Public Const WM_DISPLAYCHANGE As Integer = &H7E
        Public Const WM_NCHITTEST As Integer = &H84
        Public Const WM_SETCURSOR As Integer = &H20
        Public Const WM_NCLBUTTONDBLCLK As Integer = &HA3
        Public Const WM_NCRBUTTONUP As Integer = &HA5
        Public Const WM_LBUTTONDBLCLK As Integer = &H203
        Public Const WM_RBUTTONUP As Integer = &H205
        Public Const WM_ENTERSIZEMOVE As Integer = &H231
        Public Const WM_EXITSIZEMOVE As Integer = &H232
        Public Const WM_DPICHANGED As Integer = &H2E0
        Public Const WM_LBUTTONDOWN As Integer = &H201

        Public Const MA_NOACTIVATE As Integer = 3

        ' Risultati di WM_NCHITTEST
        Public Const HTTRANSPARENT As Integer = -1
        Public Const HTCLIENT As Integer = 1
        Public Const HTCAPTION As Integer = 2
        Public Const HTLEFT As Integer = 10
        Public Const HTRIGHT As Integer = 11
        Public Const HTTOP As Integer = 12
        Public Const HTTOPLEFT As Integer = 13
        Public Const HTTOPRIGHT As Integer = 14
        Public Const HTBOTTOM As Integer = 15
        Public Const HTBOTTOMLEFT As Integer = 16
        Public Const HTBOTTOMRIGHT As Integer = 17

        ' Stili
        Public Const WS_CHILD As Integer = &H40000000
        Public Const WS_VISIBLE As Integer = &H10000000
        Public Const WS_CLIPSIBLINGS As Integer = &H4000000
        Public Const WS_CLIPCHILDREN As Integer = &H2000000
        Public Const WS_EX_LAYERED As Integer = &H80000
        Public Const WS_EX_TOOLWINDOW As Integer = &H80
        Public Const WS_EX_NOACTIVATE As Integer = &H8000000
        Public Const WS_EX_TRANSPARENT As Integer = &H20

        Public Const LWA_ALPHA As Integer = &H2

        ' SetWindowPos
        Public Shared ReadOnly HWND_TOP As IntPtr = IntPtr.Zero
        Public Shared ReadOnly HWND_BOTTOM As New IntPtr(1)
        Public Const SWP_NOSIZE As UInteger = &H1UI
        Public Const SWP_NOMOVE As UInteger = &H2UI
        Public Const SWP_NOZORDER As UInteger = &H4UI
        Public Const SWP_NOACTIVATE As UInteger = &H10UI
        Public Const SWP_SHOWWINDOW As UInteger = &H40UI

        Public Const SW_HIDE As Integer = 0
        Public Const SW_SHOWNA As Integer = 8

        Public Const SMTO_NORMAL As UInteger = &H0UI
        Public Const SMTO_ABORTIFHUNG As UInteger = &H2UI

        Public Const WH_MOUSE_LL As Integer = 14

        Public Const RGN_OR As Integer = 2
        Public Const RGN_DIFF As Integer = 4

        Public Const MDT_EFFECTIVE_DPI As Integer = 0
        Public Const MONITOR_DEFAULTTONEAREST As UInteger = 2UI

        Public Delegate Function EnumWindowsProc(hwnd As IntPtr, lParam As IntPtr) As Boolean
        Public Delegate Function LowLevelMouseProc(nCode As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr

        ' ---- user32 ----
        <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
        Public Shared Function FindWindow(lpClassName As String, lpWindowName As String) As IntPtr
        End Function

        <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
        Public Shared Function FindWindowEx(parent As IntPtr, childAfter As IntPtr, className As String, windowName As String) As IntPtr
        End Function

        <DllImport("user32.dll")>
        Public Shared Function EnumWindows(proc As EnumWindowsProc, lParam As IntPtr) As Boolean
        End Function

        <DllImport("user32.dll", SetLastError:=True)>
        Public Shared Function SendMessageTimeout(hWnd As IntPtr, msg As UInteger, wParam As IntPtr, lParam As IntPtr,
            flags As UInteger, timeout As UInteger, <Out> ByRef result As IntPtr) As IntPtr
        End Function

        <DllImport("user32.dll")>
        Public Shared Function IsWindow(hWnd As IntPtr) As Boolean
        End Function

        <DllImport("user32.dll")>
        Public Shared Function IsWindowVisible(hWnd As IntPtr) As Boolean
        End Function

        <DllImport("user32.dll")>
        Public Shared Function ShowWindow(hWnd As IntPtr, nCmdShow As Integer) As Boolean
        End Function

        <DllImport("user32.dll")>
        Public Shared Function GetWindowRect(hWnd As IntPtr, <Out> ByRef rect As RECT) As Boolean
        End Function

        <DllImport("user32.dll")>
        Public Shared Function GetClientRect(hWnd As IntPtr, <Out> ByRef rect As RECT) As Boolean
        End Function

        <DllImport("user32.dll")>
        Public Shared Function ScreenToClient(hWnd As IntPtr, ByRef pt As WinPoint) As Boolean
        End Function

        <DllImport("user32.dll")>
        Public Shared Function ClientToScreen(hWnd As IntPtr, ByRef pt As WinPoint) As Boolean
        End Function

        <DllImport("user32.dll", SetLastError:=True)>
        Public Shared Function SetWindowPos(hWnd As IntPtr, after As IntPtr, x As Integer, y As Integer, cx As Integer, cy As Integer, flags As UInteger) As Boolean
        End Function

        <DllImport("user32.dll", SetLastError:=True)>
        Public Shared Function SetLayeredWindowAttributes(hwnd As IntPtr, crKey As UInteger, alpha As Byte, flags As UInteger) As Boolean
        End Function

        <DllImport("user32.dll")>
        Public Shared Function SetWindowRgn(hWnd As IntPtr, hRgn As IntPtr, redraw As Boolean) As Integer
        End Function

        <DllImport("user32.dll")>
        Public Shared Function BeginPaint(hwnd As IntPtr, <Out> ByRef ps As PAINTSTRUCT) As IntPtr
        End Function

        <DllImport("user32.dll")>
        Public Shared Function EndPaint(hwnd As IntPtr, ByRef ps As PAINTSTRUCT) As Boolean
        End Function

        <DllImport("user32.dll")>
        Public Shared Function InvalidateRect(hwnd As IntPtr, rect As IntPtr, [erase] As Boolean) As Boolean
        End Function

        <DllImport("user32.dll")>
        Public Shared Function WindowFromPoint(pt As WinPoint) As IntPtr
        End Function

        <DllImport("user32.dll")>
        Public Shared Function GetAncestor(hwnd As IntPtr, flags As UInteger) As IntPtr
        End Function

        <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
        Public Shared Function GetClassName(hWnd As IntPtr, name As System.Text.StringBuilder, max As Integer) As Integer
        End Function

        <DllImport("user32.dll")>
        Public Shared Function SetForegroundWindow(hWnd As IntPtr) As Boolean
        End Function

        <DllImport("user32.dll")>
        Public Shared Function GetDoubleClickTime() As UInteger
        End Function

        <DllImport("user32.dll")>
        Public Shared Function GetSystemMetrics(index As Integer) As Integer
        End Function
        Public Const SM_CXDOUBLECLK As Integer = 36
        Public Const SM_CYDOUBLECLK As Integer = 37

        <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
        Public Shared Function RegisterWindowMessage(name As String) As UInteger
        End Function

        <DllImport("user32.dll", SetLastError:=True)>
        Public Shared Function SetWindowsHookEx(idHook As Integer, fn As LowLevelMouseProc, hMod As IntPtr, threadId As UInteger) As IntPtr
        End Function

        <DllImport("user32.dll")>
        Public Shared Function UnhookWindowsHookEx(hhk As IntPtr) As Boolean
        End Function

        <DllImport("user32.dll")>
        Public Shared Function CallNextHookEx(hhk As IntPtr, nCode As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
        End Function

        <DllImport("user32.dll")>
        Public Shared Function GetDpiForWindow(hwnd As IntPtr) As UInteger
        End Function

        <DllImport("user32.dll")>
        Public Shared Function MonitorFromPoint(pt As WinPoint, flags As UInteger) As IntPtr
        End Function

        <DllImport("shcore.dll")>
        Public Shared Function GetDpiForMonitor(hmonitor As IntPtr, dpiType As Integer, <Out> ByRef dpiX As UInteger, <Out> ByRef dpiY As UInteger) As Integer
        End Function

        ' ---- gdi32 ----
        <DllImport("gdi32.dll")>
        Public Shared Function CreateRectRgn(l As Integer, t As Integer, r As Integer, b As Integer) As IntPtr
        End Function

        <DllImport("gdi32.dll")>
        Public Shared Function CombineRgn(dest As IntPtr, src1 As IntPtr, src2 As IntPtr, mode As Integer) As Integer
        End Function

        <DllImport("gdi32.dll")>
        Public Shared Function DeleteObject(obj As IntPtr) As Boolean
        End Function

        ' ---- kernel32 ----
        <DllImport("kernel32.dll", CharSet:=CharSet.Unicode)>
        Public Shared Function GetModuleHandle(name As String) As IntPtr
        End Function

        ' ---- Aggiunte per l'approccio B (finestre che disegnano da sé) ----
        Public Const WM_SETFOCUS As Integer = &H7
        Public Const WM_KILLFOCUS As Integer = &H8
        Public Const WM_DRAWITEM As Integer = &H2B
        Public Const WM_MEASUREITEM As Integer = &H2C
        Public Const WM_WINDOWPOSCHANGED As Integer = &H47
        Public Const WM_GETDLGCODE As Integer = &H87
        Public Const WM_KEYDOWN As Integer = &H100
        Public Const WM_CHAR As Integer = &H102
        Public Const WM_INITMENUPOPUP As Integer = &H117
        Public Const WM_MENUCHAR As Integer = &H120
        Public Const WM_MOUSEMOVE As Integer = &H200
        Public Const WM_LBUTTONUP As Integer = &H202
        Public Const WM_RBUTTONDOWN As Integer = &H204
        Public Const WM_MOUSEWHEEL As Integer = &H20A
        Public Const WM_CAPTURECHANGED As Integer = &H215
        Public Const WM_MOUSELEAVE As Integer = &H2A3
        Public Const DLGC_WANTALLKEYS As Integer = &H4
        Public Const SM_CXDRAG As Integer = 68
        Public Const SM_CYDRAG As Integer = 69
        Public Const TPM_RETURNCMD As UInteger = &H100UI, TPM_RIGHTBUTTON As UInteger = &H2UI
        Public Const MF_STRING As UInteger = &H0UI, MF_SEPARATOR As UInteger = &H800UI
        Public Const TME_LEAVE As UInteger = &H2UI
        Public Const ULW_ALPHA As Integer = &H2
        Public Const AC_SRC_OVER As Byte = 0, AC_SRC_ALPHA As Byte = 1

        <StructLayout(LayoutKind.Sequential)>
        Public Structure WinSize
            Public cx, cy As Integer
            Public Sub New(w As Integer, h As Integer)
                cx = w
                cy = h
            End Sub
        End Structure

        <StructLayout(LayoutKind.Sequential, Pack:=1)>
        Public Structure BLENDFUNCTION
            Public BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat As Byte
        End Structure

        <StructLayout(LayoutKind.Sequential)>
        Public Structure TRACKMOUSEEVENTDATA
            Public cbSize As Integer
            Public dwFlags As UInteger
            Public hwndTrack As IntPtr
            Public dwHoverTime As UInteger
        End Structure

        <DllImport("user32.dll", SetLastError:=True)>
        Public Shared Function UpdateLayeredWindow(hwnd As IntPtr, hdcDst As IntPtr, pptDst As IntPtr, ByRef psize As WinSize,
            hdcSrc As IntPtr, ByRef pptSrc As WinPoint, crKey As UInteger, ByRef pblend As BLENDFUNCTION, dwFlags As Integer) As Boolean
        End Function

        <DllImport("user32.dll")>
        Public Shared Function GetDC(hwnd As IntPtr) As IntPtr
        End Function
        <DllImport("user32.dll")>
        Public Shared Function ReleaseDC(hwnd As IntPtr, hdc As IntPtr) As Integer
        End Function
        <DllImport("gdi32.dll")>
        Public Shared Function CreateCompatibleDC(hdc As IntPtr) As IntPtr
        End Function
        <DllImport("gdi32.dll")>
        Public Shared Function DeleteDC(hdc As IntPtr) As Boolean
        End Function
        <DllImport("gdi32.dll")>
        Public Shared Function SelectObject(hdc As IntPtr, obj As IntPtr) As IntPtr
        End Function
        <DllImport("user32.dll")>
        Public Shared Function SetFocus(hwnd As IntPtr) As IntPtr
        End Function
        <DllImport("user32.dll")>
        Public Shared Function GetFocus() As IntPtr
        End Function
        <DllImport("user32.dll")>
        Public Shared Function SetCapture(hwnd As IntPtr) As IntPtr
        End Function
        <DllImport("user32.dll")>
        Public Shared Function ReleaseCapture() As Boolean
        End Function
        <DllImport("user32.dll")>
        Public Shared Function GetKeyState(vk As Integer) As Short
        End Function
        <DllImport("user32.dll")>
        Public Shared Function GetCursorPos(<Out> ByRef pt As WinPoint) As Boolean
        End Function
        <DllImport("user32.dll")>
        Public Shared Function TrackMouseEvent(ByRef tme As TRACKMOUSEEVENTDATA) As Boolean
        End Function
        <DllImport("user32.dll")>
        Public Shared Function CreatePopupMenu() As IntPtr
        End Function
        <DllImport("user32.dll")>
        Public Shared Function DestroyMenu(hMenu As IntPtr) As Boolean
        End Function
        <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
        Public Shared Function InsertMenu(hMenu As IntPtr, position As UInteger, flags As UInteger, id As UIntPtr, text As String) As Boolean
        End Function
        Public Const MF_BYPOSITION As UInteger = &H400UI
        <DllImport("user32.dll")>
        Public Shared Function TrackPopupMenuEx(hMenu As IntPtr, flags As UInteger, x As Integer, y As Integer, hwnd As IntPtr, tpm As IntPtr) As Integer
        End Function

        Public Shared Function KeyDown(vk As Integer) As Boolean
            Return (GetKeyState(vk) And &H8000) <> 0
        End Function

        ' ---- Aiuti ----
        Public Shared Function GetClassName(hwnd As IntPtr) As String
            Dim sb As New System.Text.StringBuilder(256)
            GetClassName(hwnd, sb, sb.Capacity)
            Return sb.ToString()
        End Function

        ''' <summary>DPI effettivo del monitor che contiene il punto (in pixel fisici).</summary>
        Public Shared Function DpiAt(x As Integer, y As Integer) As Integer
            Try
                Dim mon = MonitorFromPoint(New WinPoint(x, y), MONITOR_DEFAULTTONEAREST)
                Dim dx, dy As UInteger
                If GetDpiForMonitor(mon, MDT_EFFECTIVE_DPI, dx, dy) = 0 AndAlso dx > 0 Then Return CInt(dx)
            Catch
                ' shcore non disponibile
            End Try
            Return 96
        End Function

    End Class

End Namespace
