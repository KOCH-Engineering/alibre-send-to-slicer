' KOCH Send to Slicer - watches the slicer after a send: presses "A" (Arrange) once the new parts are loaded,
' and sends the files again if PrusaSlicer's startup question about a configuration update swallowed them
'
' PrusaSlicer has no command-line switch that arranges parts loaded into the GUI, so after a send we
' wait in the background until PrusaSlicer has finished loading (CPU quiet, main window enabled - i.e.
' no dialog such as the multi-part question open) and then press A in its window.
' When PrusaSlicer starts with a "Configuration update" question (often after new printer profiles, e.g. for the
' INDX), the files given on its command line are not loaded. If such a window was seen, the files are sent once
' more to the running PrusaSlicer (--single-instance adds them to it) when it is ready.
Imports System.Diagnostics
Imports System.IO
Imports System.Linq
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Threading

Namespace KochSendToSlicer

    Public Module Arranger

        <DllImport("user32.dll")> Private Function SetForegroundWindow(h As IntPtr) As Boolean
        End Function
        <DllImport("user32.dll")> Private Function GetForegroundWindow() As IntPtr
        End Function
        <DllImport("user32.dll")> Private Function IsWindowEnabled(h As IntPtr) As Boolean
        End Function
        <DllImport("user32.dll")> Private Function IsIconic(h As IntPtr) As Boolean
        End Function
        <DllImport("user32.dll")> Private Function ShowWindow(h As IntPtr, cmd As Integer) As Boolean
        End Function
        <DllImport("user32.dll")> Private Sub keybd_event(vk As Byte, scan As Byte, flags As UInteger, extra As UIntPtr)
        End Sub

        Private Const VK_A As Byte = &H41
        Private Const KEYUP As UInteger = 2

        ''' <summary>Starts a background wait; returns at once so Alibre stays responsive.</summary>
        Public Sub ArrangeWhenLoaded(exe As String, files As IList(Of String), arrange As Boolean)
            Dim t As New Thread(Sub() Run(exe, files, arrange)) With {.IsBackground = True, .Name = "KOCH arrange"}
            t.Start()
        End Sub

        Private Sub Run(exe As String, files As IList(Of String), arrange As Boolean)
            Try
                Dim objectCount = files.Count
                Dim watchUpdate = SlicerLocator.IsPrusa(exe)
                Dim updateSeen = False, resent = False
                Dim titlesLogged As New HashSet(Of String)
                Dim deadline = DateTime.Now.AddSeconds(90 + objectCount)
                Thread.Sleep(1500)
                Dim started = DateTime.Now
                Dim lastCpu = TimeSpan.Zero
                Dim quiet = 0
                Dim samples = 0
                Dim sawBusy = False
                Do While DateTime.Now < deadline
                    Thread.Sleep(500)
                    Dim p = FindSlicer(exe)
                    If p Is Nothing Then Continue Do
                    Dim cpu As TimeSpan
                    Try
                        p.Refresh()
                        cpu = p.TotalProcessorTime
                    Catch
                        Continue Do
                    End Try
                    Dim busy = (cpu - lastCpu).TotalMilliseconds
                    lastCpu = cpu
                    samples += 1
                    If samples > 1 AndAlso busy > 150 Then sawBusy = True
                    Dim h = p.MainWindowHandle
                    ' the slicer's other windows: note their titles, and whether one is the configuration update question
                    ' (before PrusaSlicer's main window exists, the question itself can be the "main" window)
                    For Each t In OtherWindowTitles(p.Id, IntPtr.Zero)
                        Dim isUpdate = IsUpdateQuestion(t)
                        ' only the slicer's dialogs are logged, not its main window (its title holds the model's name)
                        If (isUpdate OrElse t.IndexOf("Slicer", StringComparison.OrdinalIgnoreCase) < 0) AndAlso titlesLogged.Add(t) Then Plugin.Log("Slicer window: '" & t & "'")
                        If watchUpdate AndAlso Not resent AndAlso isUpdate Then
                            updateSeen = True
                            deadline = DateTime.Now.AddSeconds(90 + objectCount)   ' the user may take a while to answer
                        End If
                    Next
                    Dim enabled = h <> IntPtr.Zero AndAlso IsWindowEnabled(h)
                    ' quiet = under ~25 % of one core for two samples, and no dialog open (main window enabled)
                    If busy < 120 AndAlso enabled Then quiet += 1 Else quiet = 0
                    If samples <= 3 OrElse samples Mod 4 = 0 Then Plugin.Log(String.Format("Arrange: pid {0}, window {1}, enabled {2}, cpu {3:0} ms/0.5 s, seen busy {4}",
                                                                         p.Id, h <> IntPtr.Zero, enabled, busy, sawBusy))
                    ' only after PrusaSlicer has actually been busy loading (or after 8 s, for very small parts)
                    If quiet >= 2 AndAlso samples > 2 AndAlso (sawBusy OrElse (DateTime.Now - started).TotalSeconds > 8) Then
                        If updateSeen AndAlso Not resent AndAlso OtherWindowTitles(p.Id, IntPtr.Zero).Any(AddressOf IsUpdateQuestion) Then
                            quiet = 0   ' still asking - wait for the answer
                            Continue Do
                        End If
                        If updateSeen AndAlso Not resent Then
                            ' the configuration update question was answered - the files from the command line were lost
                            resent = True
                            Plugin.Log("Slicer showed a configuration update at start - sending the " & objectCount & " files again")
                            SlicerLocator.Open(exe, files)
                            quiet = 0 : sawBusy = False : samples = 0
                            started = DateTime.Now
                            deadline = DateTime.Now.AddSeconds(90 + objectCount)
                            Thread.Sleep(1500)
                            Continue Do
                        End If
                        If Not arrange Then Return
                        If IsIconic(h) Then ShowWindow(h, 9)
                        SetForegroundWindow(h)
                        Thread.Sleep(300)
                        If GetForegroundWindow() <> h Then
                            Plugin.Log("Arrange: could not bring the slicer to the front - press A yourself")
                            Return
                        End If
                        ' send A straight to the 3D view, so it works even if keyboard focus is in the object list
                        Dim canvas = FindCanvas(h)
                        If canvas <> IntPtr.Zero Then
                            PostMessage(canvas, WM_KEYDOWN, New IntPtr(VK_A), New IntPtr(1))
                            PostMessage(canvas, WM_CHAR, New IntPtr(AscW("a"c)), New IntPtr(1))
                            PostMessage(canvas, WM_KEYUP, New IntPtr(VK_A), New IntPtr(&HC0000001))
                            Plugin.Log("Arrange: sent A to the 3D view (" & ClassOf(canvas) & ") after " & CInt((DateTime.Now - started).TotalSeconds) & " s")
                        Else
                            keybd_event(VK_A, 0, 0, UIntPtr.Zero)
                            keybd_event(VK_A, 0, KEYUP, UIntPtr.Zero)
                            Plugin.Log("Arrange: pressed A in the slicer window (3D view not found) after " & CInt((DateTime.Now - started).TotalSeconds) & " s")
                        End If
                        Return
                    End If
                Loop
                Plugin.Log("Arrange: the slicer did not become ready in time")
            Catch ex As Exception
                Plugin.Log("Arrange failed: " & ex.Message)
            End Try
        End Sub

        <DllImport("user32.dll")> Private Function PostMessage(h As IntPtr, msg As UInteger, wp As IntPtr, lp As IntPtr) As Boolean
        End Function
        Private Delegate Function EnumProc(h As IntPtr, l As IntPtr) As Boolean
        <DllImport("user32.dll")> Private Function EnumChildWindows(parent As IntPtr, cb As EnumProc, l As IntPtr) As Boolean
        End Function
        <DllImport("user32.dll", CharSet:=CharSet.Unicode)> Private Function GetClassName(h As IntPtr, sb As StringBuilder, n As Integer) As Integer
        End Function
        <DllImport("user32.dll")> Private Function IsWindowVisible(h As IntPtr) As Boolean
        End Function
        <DllImport("user32.dll")> Private Function GetWindowRect(h As IntPtr, ByRef r As RECT) As Boolean
        End Function
        <StructLayout(LayoutKind.Sequential)> Private Structure RECT
            Public Left, Top, Right, Bottom As Integer
        End Structure
        Private Const WM_KEYDOWN As UInteger = &H100, WM_KEYUP As UInteger = &H101, WM_CHAR As UInteger = &H102

        Private Function ClassOf(h As IntPtr) As String
            Dim sb As New StringBuilder(256)
            GetClassName(h, sb, sb.Capacity)
            Return sb.ToString()
        End Function

        ''' <summary>The OpenGL 3D view: a child window whose class mentions GLCanvas, else the largest visible child.</summary>
        Private Function FindCanvas(main As IntPtr) As IntPtr
            Dim gl = IntPtr.Zero, biggest = IntPtr.Zero
            Dim bigArea = 0L
            EnumChildWindows(main, Function(ch, l)
                                       If Not IsWindowVisible(ch) Then Return True
                                       Dim c = ClassOf(ch)
                                       If gl = IntPtr.Zero AndAlso c.IndexOf("GLCanvas", StringComparison.OrdinalIgnoreCase) >= 0 Then gl = ch
                                       Dim r As RECT
                                       If GetWindowRect(ch, r) Then
                                           Dim a = CLng(r.Right - r.Left) * (r.Bottom - r.Top)
                                           If a > bigArea Then bigArea = a : biggest = ch
                                       End If
                                       Return True
                                   End Function, IntPtr.Zero)
            Return If(gl <> IntPtr.Zero, gl, biggest)
        End Function

        <DllImport("user32.dll")> Private Function EnumWindows(cb As EnumProc, l As IntPtr) As Boolean
        End Function
        <DllImport("user32.dll")> Private Function GetWindowThreadProcessId(h As IntPtr, ByRef pid As Integer) As Integer
        End Function
        <DllImport("user32.dll", CharSet:=CharSet.Unicode)> Private Function GetWindowText(h As IntPtr, sb As StringBuilder, n As Integer) As Integer
        End Function

        ''' <summary>Titles of the slicer's visible top-level windows other than its main window (dialogs).</summary>
        Private Function OtherWindowTitles(pid As Integer, main As IntPtr) As List(Of String)
            Dim res As New List(Of String)
            EnumWindows(Function(w, l)
                            Dim wp As Integer
                            GetWindowThreadProcessId(w, wp)
                            If wp = pid AndAlso w <> main AndAlso IsWindowVisible(w) Then
                                Dim sb As New StringBuilder(256)
                                GetWindowText(w, sb, sb.Capacity)
                                If sb.Length > 0 Then res.Add(sb.ToString())
                            End If
                            Return True
                        End Function, IntPtr.Zero)
            Return res
        End Function

        ''' <summary>PrusaSlicer's question at start: "Configuration update" (also "Configuration updates", "... is available").</summary>
        Private Function IsUpdateQuestion(title As String) As Boolean
            Return title.IndexOf("configuration update", StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                   title.IndexOf("config update", StringComparison.OrdinalIgnoreCase) >= 0
        End Function

        ''' <summary>The running PrusaSlicer with a main window (the one started from this exe if it can tell).</summary>
        Private Function FindSlicer(exe As String) As Process
            Dim procs = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(exe))
            Dim withWindow = procs.Where(Function(p) p.MainWindowHandle <> IntPtr.Zero).ToList()
            For Each p In withWindow
                Try
                    If String.Equals(p.MainModule.FileName, exe, StringComparison.OrdinalIgnoreCase) Then Return p
                Catch
                End Try
            Next
            Return withWindow.FirstOrDefault()
        End Function

    End Module

End Namespace
