Public Class istruzioni
    Private Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        MsgBox("Trucchi: CTRL +" _
               + vbCrLf + "F1: 100.000 punti" _
               + vbCrLf + "F2: 999.999 vite" _
               + vbCrLf + "F3: Intervallo Missili = 1 secondo" _
               + vbCrLf + "F4: + 45 punti" _
               + vbCrLf + "F5: + 3 vite", MsgBoxStyle.Information, "Tabella Trucchi")
    End Sub
End Class