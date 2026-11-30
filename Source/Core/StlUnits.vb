Option Strict Off
' KOCH Send to Slicer - STL files carry no units, and slicers read them as millimetres. If Alibre's
' System Options -> STL -> Output Units is set to inches (or feet), the parts arrive 25.4 (304.8) times
' too small. After each STL export the size of the file is compared with the part's size from Alibre,
' and a file written in inches or feet is scaled to millimetres. Always on; logged. (CADmatt, issue #1)
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions

Namespace KochSendToSlicer

    Public Module StlUnits

        Private ReadOnly Units As (Factor As Double, Name As String)() = {(25.4, "inches"), (304.8, "feet")}

        ''' <summary>Scales the STL to millimetres if it was written in inches or feet. Returns the factor used (1 = unchanged).</summary>
        Public Function FixUnits(stlPath As String, session As Object, partName As String) As Double
            Try
                Dim modelMm = ModelSizeMm(session)
                If modelMm <= 0 Then Return 1
                Dim stl = StlSize(stlPath)
                If stl <= 0 Then Return 1
                Dim ratio = modelMm / stl
                For Each u In Units
                    If Math.Abs(ratio / u.Factor - 1) < 0.02 Then
                        Scale(stlPath, u.Factor)
                        Plugin.Log(String.Format(CultureInfo.InvariantCulture,
                            "STL units: {0} was written in {1} (part {2:0.###} mm, file {3:0.###}) - scaled x{4} to millimetres",
                            partName, u.Name, modelMm, stl, u.Factor))
                        Return u.Factor
                    End If
                Next
                If Math.Abs(ratio - 1) > 0.02 Then
                    Plugin.Log(String.Format(CultureInfo.InvariantCulture,
                        "STL units: {0} - part {1:0.###} mm, file {2:0.###} (ratio {3:0.###}) - left unchanged", partName, modelMm, stl, ratio))
                End If
            Catch ex As Exception
                Plugin.Log("STL units check of " & partName & " failed: " & ex.Message)
            End Try
            Return 1
        End Function

        ' the largest side of the part's bounding box, in mm (Alibre's API works in centimetres)
        Private Function ModelSizeMm(session As Object) As Double
            Dim props As Object = session.PhysicalProperties(0)      ' AD_LOW is enough for the size
            Dim lo As Object = Nothing, hi As Object = Nothing
            props.GetExtents(lo, hi)
            If lo Is Nothing OrElse hi Is Nothing Then Return 0
            Dim dx = Math.Abs(CDbl(hi.X) - CDbl(lo.X)), dy = Math.Abs(CDbl(hi.Y) - CDbl(lo.Y)), dz = Math.Abs(CDbl(hi.Z) - CDbl(lo.Z))
            Return Math.Max(dx, Math.Max(dy, dz)) * 10.0
        End Function

        Private Function IsBinary(data As Byte()) As Boolean
            If data.Length < 84 Then Return False
            Dim n = BitConverter.ToUInt32(data, 80)
            Return 84L + 50L * n = data.Length
        End Function

        ' the largest side of the bounding box of the vertices in the file
        Private Function StlSize(p As String) As Double
            Dim data = File.ReadAllBytes(p)
            Dim mn = {Double.MaxValue, Double.MaxValue, Double.MaxValue}
            Dim mx = {Double.MinValue, Double.MinValue, Double.MinValue}
            Dim add = Sub(x As Double, y As Double, z As Double)
                          Dim v = {x, y, z}
                          For k = 0 To 2
                              If v(k) < mn(k) Then mn(k) = v(k)
                              If v(k) > mx(k) Then mx(k) = v(k)
                          Next
                      End Sub
            If IsBinary(data) Then
                Dim n = CInt(BitConverter.ToUInt32(data, 80))
                For t = 0 To n - 1
                    Dim o = 84 + t * 50 + 12
                    For v = 0 To 2
                        Dim q = o + v * 12
                        add(BitConverter.ToSingle(data, q), BitConverter.ToSingle(data, q + 4), BitConverter.ToSingle(data, q + 8))
                    Next
                Next
            Else
                For Each m As Match In Regex.Matches(Encoding.ASCII.GetString(data), "vertex\s+(\S+)\s+(\S+)\s+(\S+)")
                    add(Double.Parse(m.Groups(1).Value, CultureInfo.InvariantCulture),
                        Double.Parse(m.Groups(2).Value, CultureInfo.InvariantCulture),
                        Double.Parse(m.Groups(3).Value, CultureInfo.InvariantCulture))
                Next
            End If
            If mn(0) = Double.MaxValue Then Return 0
            Return Math.Max(mx(0) - mn(0), Math.Max(mx(1) - mn(1), mx(2) - mn(2)))
        End Function

        Private Sub Scale(p As String, f As Double)
            Dim data = File.ReadAllBytes(p)
            If IsBinary(data) Then
                Dim n = CInt(BitConverter.ToUInt32(data, 80))
                For t = 0 To n - 1
                    Dim o = 84 + t * 50 + 12          ' the normal (first 12 bytes) keeps its direction
                    For k = 0 To 8
                        Dim q = o + k * 4
                        Dim b = BitConverter.GetBytes(CSng(BitConverter.ToSingle(data, q) * f))
                        Buffer.BlockCopy(b, 0, data, q, 4)
                    Next
                Next
                File.WriteAllBytes(p, data)
            Else
                Dim text = Encoding.ASCII.GetString(data)
                text = Regex.Replace(text, "(vertex\s+)(\S+)(\s+)(\S+)(\s+)(\S+)",
                    Function(m) m.Groups(1).Value & S(m.Groups(2).Value, f) & m.Groups(3).Value & S(m.Groups(4).Value, f) &
                                m.Groups(5).Value & S(m.Groups(6).Value, f))
                File.WriteAllText(p, text, Encoding.ASCII)
            End If
        End Sub

        Private Function S(v As String, f As Double) As String
            Return (Double.Parse(v, CultureInfo.InvariantCulture) * f).ToString("R", CultureInfo.InvariantCulture)
        End Function
    End Module

End Namespace
